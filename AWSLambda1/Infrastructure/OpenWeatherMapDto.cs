using System.Text.Json.Serialization;

namespace AWSLambda1.Infrastructure;

/// <summary>
/// OpenWeatherMap 5 day forecast API のレスポンス用 DTO
/// </summary>
internal class ForecastResponse
{
    [JsonPropertyName("list")]
    public List<ForecastItem> List { get; set; } = new();
}

internal class ForecastItem
{
    [JsonPropertyName("dt")]
    public long Dt { get; set; }

    [JsonPropertyName("weather")]
    public List<WeatherItem> Weather { get; set; } = new();
}

internal class WeatherItem
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("main")]
    public string Main { get; set; } = string.Empty;
}
