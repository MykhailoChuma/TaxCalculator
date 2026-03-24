using Microsoft.EntityFrameworkCore;
using TaxCalculator.Application.Handlers;
using TaxCalculator.Application.Interfaces;
using TaxCalculator.Application.TaxStrategies;
using TaxCalculator.Application.UseCases;
using TaxCalculator.Domain;
using TaxCalculator.Infrastructure;
using TaxCalculator.Infrastructure.Data;
using TaxCalculator.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<TaxDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("TaxCalculator.Infrastructure")
    )); 
builder.Services.AddScoped<ITaxBandRepository, TaxBandRepository>();
builder.Services.AddScoped<ITaxCalculationStrategy, TaxCalculationStrategy>();
builder.Services.AddSingleton<IEventProducer, KafkaProducer>();
builder.Services.AddScoped<SalaryCalculateUseCase>();
builder.Services.AddScoped<SalaryCalculatedHandler>();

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
