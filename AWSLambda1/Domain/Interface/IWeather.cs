using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSLambda1.Domain
{
    /// <summary>
    /// 天気予報を取得し、今日・明日の雨の有無を判定するインターフェース
    /// </summary>
    public interface IWeather
    {
        /// <summary>
        /// 今日または明日に雨の予報があるかどうかを非同期で取得します。
        /// </summary>
        /// <returns>雨の予報がある場合 true</returns>
        Task<bool> HasRainTodayOrTomorrowAsync(CancellationToken cancellationToken = default);
    }
}
