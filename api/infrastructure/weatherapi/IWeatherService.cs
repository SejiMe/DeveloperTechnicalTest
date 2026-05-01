using System;

namespace api.infrastructure.weatherapi;

public interface IWeatherService
{
    Task<TemperatureResponse> GetTemperatureAsync(CancellationToken cancellationToken, float? latitude = 14.6042f, float? longitude = 120.9822f);
}
