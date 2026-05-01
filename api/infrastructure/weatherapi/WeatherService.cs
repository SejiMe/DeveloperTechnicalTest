using System;

namespace api.infrastructure.weatherapi;

public class WeatherService : IWeatherService
{
     private readonly HttpClient _httpClient;
    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<TemperatureResponse> GetTemperatureAsync(CancellationToken cancellationToken, float? latitude = 14.6042f, float? longitude = 120.9822f)
    {
        // Defaults to NCR if argument is null
        string url = $"v1/forecast?latitude={latitude}&longitude={longitude}&current=temperature_2m&forecast_days=1";

        var result = await _httpClient.GetFromJsonAsync<OpenMeteoResponse>(url,cancellationToken);

        if (result?.Current is null)
            throw new InvalidOperationException("Weather data was not available.");

        return new TemperatureResponse
        {
            Temperature = result.Current.Temperature,
            Unit = "°C"
        };
    }
}
