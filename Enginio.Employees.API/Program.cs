using Enginio.Employees.Application;
using Enginio.Employees.Presistance;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddApplication();

builder.Services.AddPersistance(builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new Exception("Connection string not configured"));

builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Trace);


var app = builder.Build();



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
