using Microsoft.EntityFrameworkCore;
using StajProje.Data;
using StajProje.Interfaces;
using StajProje.Repositories;
using StajProje.Services;
using StajProje.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS ekleyin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

// Database connection with PostGIS support
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        x => x.UseNetTopologySuite()
    ));

// Register services
builder.Services.AddScoped<IPointService, PointService>();
builder.Services.AddScoped<IPolygonService, PolygonService>();
builder.Services.AddScoped<ILineService, LineService>();

builder.Services.AddScoped<IGeometryConverter, GeometryConverter>();

builder.Services.AddScoped<IPointRepository, PointRepository>();
builder.Services.AddScoped<IPolygonRepository, PolygonRepository>();
builder.Services.AddScoped<ILineRepository, LineRepository>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS'u etkinleþtirin
app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();