using CesiaGamez_20231900212.Application.Services;
using CesiaGamez_20231900212.Domain.Interfaces;
using CesiaGamez_20231900212.Infrastructure.Data;
using CesiaGamez_20231900212.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// --- DbContext ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Repositories ---
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();

// --- Domain Services ---
builder.Services.AddScoped<CategoriaDomainService>();
builder.Services.AddScoped<ProductoDomainService>();

// --- Application Services ---
builder.Services.AddScoped<CategoriaAppService>();
builder.Services.AddScoped<ProductoAppService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
