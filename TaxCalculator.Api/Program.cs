using Microsoft.EntityFrameworkCore;
using TaxCalculator.Infrastructure;
using TaxCalculator.Domain;
using TaxCalculator.Infrastructure.Data;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Application.UseCases;
using TaxCalculator.Infrastructure.Repositories;
using TaxCalculator.Application.TaxStrategies;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<TaxDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TaxCalculator.Infrastructure")
    )); 
builder.Services.AddScoped<ITaxBandRepository, TaxBandRepository>();
builder.Services.AddScoped<ITaxCalculationStrategy, TaxCalculationStrategy>();
builder.Services.AddScoped<CalculateSalaryUseCase>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Create Database and seed data.
app.ApplyMigrationsWithRetry();
app.EnsureSeedData();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
   app.UseSwagger();
   app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
