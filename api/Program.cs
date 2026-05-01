

using api.common.services;
using Microsoft.AspNetCore.Http.HttpResults;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/");
});

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddCoffeeBrewer();


var app = builder.Build();

// Configure the HTTP request pipeline.


app.MapGet("brew-coffee", async Task<Results<Ok<CoffeeResponse>, StatusCodeHttpResult>>([AsParameters] CoffeeRequest request,IBrewedCoffee _brewer, TimeProvider timeProvider, IWeatherService _weather, CancellationToken ctk)=>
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
    var temp = await _weather.GetTemperatureAsync(ctk,request.lat, request.longi);
    string message = temp.Temperature switch
    {
        > 30 => "Your refreshing iced coffee is ready",
        _ => "Your piping hot coffee is ready"
    };
    CoffeeResponse objj = new(message, utcNow) ;
    return TypedResults.Ok(objj);
    
});



app.MapOpenApi();
app.MapScalarApiReference();


app.UseHttpsRedirection();


app.Run();
public record CoffeeResponse(string message, DateTime prepared);
public record CoffeeRequest(float? lat, float? longi);
