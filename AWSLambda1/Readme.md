# 洗濯判定 AWS Lambda

このプロジェクトは、天気予報 API を使って **今日と明日に雨の予報があるか** を調べ、  
雨があれば **「洗濯NG」**、雨がなければ **「洗濯OK」** を返す AWS Lambda 関数です。

## 何をするか

- [OpenWeatherMap](https://openweathermap.org/) の 5 日間天気予報 API を呼び出します。
- 取得した予報のうち **今日と明日** のデータだけを見て、雨・雷・霧雨の予報があるか判定します。
- 雨系の予報が **1 件でもあれば** → **洗濯NG**
- 雨系の予報が **なければ** → **洗濯OK**

Lambda を実行すると、上記の結果に応じて `"洗濯OK"` または `"洗濯NG"` の文字列が返ります。

## プロジェクト構成

- **Domain** … エンティティ（`LaundryDecision`）と天気取得のインターフェース（`IWeather`）
- **Infrastructure** … OpenWeatherMap API を呼び出す実装（`WeatherRepository`）
- **Presentation** … Lambda のエントリポイント（`Function.cs`）

## 必要な設定

OpenWeatherMap の API キーが必要です。

- **Lambda 環境**: 環境変数 `OPENWEATHERMAP_APPID` または `OpenWeatherMapKey` に API キーを設定してください。
- **ローカル**: 環境変数に同じキーを設定するか、`WeatherRepository` にキーを渡して利用してください。

API キーは [OpenWeatherMap](https://openweathermap.org/api) で取得できます。

## デプロイ方法（Visual Studio）

1. ソリューションエクスプローラーでプロジェクトを右クリックし、**「Publish to AWS Lambda」** を選択します。
2. デプロイ後、AWS エクスプローラーの **AWS Lambda** ノードの下にある関数名をダブルクリックすると、関数ビューが開きます。
3. **Test Invoke** タブでデプロイ済み関数をテストできます。

## デプロイ方法（コマンドライン）

[Amazon.Lambda.Tools](https://github.com/aws/aws-extensions-for-dotnet-cli#aws-lambda-amazonlambdatools) をインストールしている場合：

```bash
dotnet tool install -g Amazon.Lambda.Tools
```

プロジェクトフォルダでデプロイ：

```bash
cd AWSLambda1
dotnet lambda deploy-function
```

## 補足

- 緯度・経度は現在 **lat=44.34, lon=10.99** で固定です。別の地域にしたい場合は `WeatherRepository.cs` の URL を変更してください。
- 設定ファイル `aws-lambda-tools-defaults.json` で、リージョンや関数名などのデフォルト値を変更できます。
