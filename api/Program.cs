

using api.common.services;
using Microsoft.AspNetCore.Http.HttpResults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddCoffeeBrewer();


var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapGet("brew-coffee", Results<Ok<CoffeeResponse>, StatusCodeHttpResult>(IBrewedCoffee _brewer, TimeProvider timeProvider)=>
{
    DateTime utcNow = timeProvider.GetUtcNow().UtcDateTime;
    DateOnly date = DateOnly.FromDateTime(utcNow);
    if(IsAprilFoolDay.Check(date))
        return TypedResults.StatusCode(StatusCodes.Status418ImATeapot);

    _brewer.BrewCoffee();
    
    if(_brewer.GetBrewedCoffee() % 5 == 0)
    {
        return TypedResults.StatusCode(StatusCodes.Status503ServiceUnavailable);
    }
        
    
    CoffeeResponse objj = new("Your piping hot coffee is ready", utcNow) ;
    return TypedResults.Ok(objj);
    
});



app.MapOpenApi();
app.MapScalarApiReference();


app.UseHttpsRedirection();


app.Run();
public record CoffeeResponse(string message, DateTime prepared);
public partial class Program;
