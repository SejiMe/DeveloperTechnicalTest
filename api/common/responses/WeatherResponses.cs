using System;
using System.Text.Json.Serialization;

namespace api.common.responses;

public sealed class OpenMeteoResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather Current { get; set; } = default!;
}

public sealed class CurrentWeather
{
    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }
}

public sealed class TemperatureResponse
{
    public double Temperature { get; set; }
    public string Unit { get; set; } = "°C";
}