using Microsoft.OpenApi;

using StrategyPattern.API.Factory;
using StrategyPattern.API.Strategies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddTransient<ILoggerStrategyServcie, ConsoleLoggerService>();
builder.Services.AddTransient<ILoggerStrategyServcie, FileLoggerService>();
builder.Services.AddTransient<ILoggerStrategyServcie, DatabaseLoggerService>();
//builder.Services.AddTransient<ILoggerStrategyServcie, EmailLogger>();

builder.Services.AddSingleton<LoggerResolver>();
builder.Services.AddSwaggerGen(c => c.SwaggerDoc("v1", new OpenApiInfo
{
    Title = "Strategy Pattern Logging API",
    Version = "v1"
}));
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Strategy Pattern Logging API V1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
