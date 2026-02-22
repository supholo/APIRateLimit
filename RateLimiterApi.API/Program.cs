using FluentValidation;
using RateLimiterApi.API.DTOs;
using RateLimiterApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterClientRequestValidator>();
builder.Services.AddInfrastructure(builder.Configuration);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();




app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

