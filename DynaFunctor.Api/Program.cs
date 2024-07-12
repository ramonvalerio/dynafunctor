using DynaFunctor.Application.Interfaces;
using DynaFunctor.Application.Services;
using DynaFunctor.Domain.Repositories;
using DynaFunctor.Domain.Services;
using DynaFunctor.Infrastructure.Data;
using DynaFunctor.Infrastructure.Repositories;
using DynaFunctor.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddScoped<ICalculatorService, CalculatorService>();
builder.Services.AddScoped<IQueryService, QueryService>();
builder.Services.AddScoped<IDataService, DataService>();
builder.Services.AddScoped<IVariableRepository, VariableRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
