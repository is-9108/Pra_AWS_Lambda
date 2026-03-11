using System.Net.Http.Json;
using System.Text.Json;
using AWSLambda1.Domain;

namespace AWSLambda1.Infrastructure
{
    /// <summary>
    /// OpenWeatherMap API を用いて天気予報を取得し、今日・明日の雨の有無を判定するリポジトリ
    /// </summary>
    internal class WeatherRepository : IWeather
    {
        private static readonly HttpClient HttpClient = new();
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5/forecast";
        private readonly string _appId;

        public WeatherRepository(string? appId = null)
        {
            _appId = appId ?? Environment.GetEnvironmentVariable("OPENWEATHERMAP_APPID")
                ?? Environment.GetEnvironmentVariable("OpenWeatherMapKey")
                ?? throw new InvalidOperationException("OpenWeatherMap の API キーを環境変数 OPENWEATHERMAP_APPID または OpenWeatherMapKey に設定してください。");
        }

        public async Task<bool> HasRainTodayOrTomorrowAsync(CancellationToken cancellationToken = default)
        {
            var url = $"{BaseUrl}?lat=35.651162&lon=139.451913&units=metric&lang=ja&appid={_appId}";
            var response = await HttpClient.GetAsync(url, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var forecast = await response.Content.ReadFromJsonAsync<ForecastResponse>(options, cancellationToken).ConfigureAwait(false)
                ?? throw new InvalidOperationException("天気予報の取得に失敗しました。");

            var today = DateTime.UtcNow.Date;
            var tomorrow = today.AddDays(1);

            foreach (var item in forecast.List)
            {
                var itemDate = DateTimeOffset.FromUnixTimeSeconds(item.Dt).UtcDateTime.Date;
                if (itemDate != today && itemDate != tomorrow)
                    continue;

                if (item.Weather.Any(IsRainCondition))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// OpenWeatherMap の weather condition id が雨系（雷・霧雨・雨）かどうか
        /// 2xx: Thunderstorm, 3xx: Drizzle, 5xx: Rain
        /// </summary>
        private static bool IsRainCondition(WeatherItem w) =>
            (w.Id >= 200 && w.Id < 300) ||
            (w.Id >= 300 && w.Id < 400) ||
            (w.Id >= 500 && w.Id < 600);
    }
}
