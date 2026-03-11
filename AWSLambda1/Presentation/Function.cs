using Amazon.Lambda.Core;
using AWSLambda1.Domain;
using AWSLambda1.Domain.Entities;
using AWSLambda1.Infrastructure;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace AWSLambda1;

public class Function
{
    private readonly IWeather _weather;

    public Function() : this(null) { }

    public Function(IWeather? weather)
    {
        _weather = weather ?? new WeatherRepository();
    }

    /// <summary>
    /// 今日・明日の天気予報を取得し、雨の予報があれば洗濯NG、なければ洗濯OK を返します。
    /// </summary>
    /// <param name="input">未使用（Lambda の入力）。</param>
    /// <param name="context">Lambda コンテキスト。</param>
    /// <returns>「洗濯OK」または「洗濯NG」</returns>
    public async Task<string> FunctionHandler(string input, ILambdaContext context)
    {
        var hasRain = await _weather.HasRainTodayOrTomorrowAsync(CancellationToken.None).ConfigureAwait(false);
        var decision = new LaundryDecision(hasRain);
        return decision.Message;
    }
}
