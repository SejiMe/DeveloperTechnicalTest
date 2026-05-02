using System.Globalization;
using System.Net.Http.Json;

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
        // Defaults to NCR if an argument is null.
        float requestedLatitude = latitude ?? 14.6042f;
        float requestedLongitude = longitude ?? 120.9822f;
        string url = string.Create(
            CultureInfo.InvariantCulture,
            $"v1/forecast?latitude={requestedLatitude}&longitude={requestedLongitude}&current=temperature_2m&forecast_days=1");

        using var response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Weather data was not available. Weather API returned {(int)response.StatusCode}.");

        var result = await response.Content.ReadFromJsonAsync<OpenMeteoResponse>(cancellationToken);

        if (result?.Current is null)
            throw new InvalidOperationException("Weather data was not available.");

        return new TemperatureResponse
        {
            Temperature = result.Current.Temperature,
            Unit = "°C"
        };
    }
}
