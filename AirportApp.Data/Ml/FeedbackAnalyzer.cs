using Microsoft.ML;
using Microsoft.ML.Data;

namespace AirportApp.Data.Ml;

/// <summary>Modelin girdisi: metin ve (eğitimde) doğru etiket.</summary>
public class TextSample
{
    public string Text { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}

/// <summary>Modelin çıktısı: tahmin edilen etiket ve her sınıfın olasılık puanı.</summary>
public class LabelPrediction
{
    [ColumnName("PredictedLabel")]
    public string PredictedLabel { get; set; } = string.Empty;

    public float[] Score { get; set; } = Array.Empty<float>();
}

/// <summary>Bir metnin analizi: duygu ve konu, her biri güven yüzdesiyle.</summary>
public record TextAnalysis(string Sentiment, float SentimentConfidence, string Category, float CategoryConfidence);

/// <summary>
/// ML.NET ile iki metin sınıflandırma modeli: duygu (Olumlu/Olumsuz/Nötr) ve konu (8 kategori).
///
/// Nasıl çalışır?
/// 1) FeaturizeText: cümleyi sayılara çevirir (kelime ve harf grupları → sayı vektörü).
/// 2) SdcaMaximumEntropy: çok sınıflı sınıflandırma algoritması; örneklerden hangi kelimelerin
///    hangi sınıfa işaret ettiğini öğrenir.
/// 3) Doğruluk, 5 katlı çapraz doğrulama ile ölçülür: veri 5 parçaya bölünür, her seferinde
///    4 parçayla eğitilip kalan 1 parçayla test edilir, sonuçların ortalaması alınır.
///
/// Singleton: model bir kez eğitilir, uygulama boyunca aynı nesne kullanılır.
/// </summary>
public sealed class FeedbackAnalyzer
{
    private static readonly Lazy<FeedbackAnalyzer> LazyInstance = new(() => new FeedbackAnalyzer());

    /// <summary>Tek örnek (ilk kullanımda eğitilir).</summary>
    public static FeedbackAnalyzer Instance => LazyInstance.Value;

    private readonly MLContext _ml = new(seed: 2026);   // sabit tohum: her seferinde aynı sonuç
    private readonly PredictionEngine<TextSample, LabelPrediction> _sentimentEngine;
    private readonly PredictionEngine<TextSample, LabelPrediction> _categoryEngine;
    private readonly object _lock = new();              // PredictionEngine aynı anda tek iş yapabilir

    /// <summary>Duygu modelinin çapraz doğrulama doğruluğu (0-1).</summary>
    public double SentimentAccuracy { get; }

    /// <summary>Konu modelinin çapraz doğrulama doğruluğu (0-1).</summary>
    public double CategoryAccuracy { get; }

    /// <summary>Eğitimde kullanılan örnek sayısı.</summary>
    public int SampleCount => TrainingData.Samples.Length;

    private FeedbackAnalyzer()
    {
        (_sentimentEngine, SentimentAccuracy) =
            Train(TrainingData.Samples.Select(s => new TextSample { Text = s.Text, Label = s.Sentiment }));
        (_categoryEngine, CategoryAccuracy) =
            Train(TrainingData.Samples.Select(s => new TextSample { Text = s.Text, Label = s.Category }));
    }

    /// <summary>Bir modeli eğitir, doğruluğunu ölçer ve tahmin motorunu döndürür.</summary>
    private (PredictionEngine<TextSample, LabelPrediction> Engine, double Accuracy) Train(IEnumerable<TextSample> samples)
    {
        IDataView data = _ml.Data.LoadFromEnumerable(samples.ToList());

        var pipeline = _ml.Transforms.Conversion.MapValueToKey("Label")                       // metin etiket → sayı
            .Append(_ml.Transforms.Text.FeaturizeText("Features", nameof(TextSample.Text)))  // metin → özellik vektörü
            .Append(_ml.MulticlassClassification.Trainers.SdcaMaximumEntropy())             // öğrenme algoritması
            .Append(_ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));             // sayı → metin etiket

        // Doğruluk ölçümü (5 katlı çapraz doğrulama)
        var folds = _ml.MulticlassClassification.CrossValidate(data, pipeline, numberOfFolds: 5);
        double accuracy = folds.Average(fold => fold.Metrics.MicroAccuracy);

        // Son model: tüm verilerle eğitilir
        ITransformer model = pipeline.Fit(data);
        var engine = _ml.Model.CreatePredictionEngine<TextSample, LabelPrediction>(model);
        return (engine, accuracy);
    }

    /// <summary>Metnin duygusunu ve konusunu tahmin eder.</summary>
    public TextAnalysis Analyze(string text)
    {
        lock (_lock)
        {
            var input = new TextSample { Text = text };
            var sentiment = _sentimentEngine.Predict(input);
            var category = _categoryEngine.Predict(input);
            return new TextAnalysis(
                sentiment.PredictedLabel, sentiment.Score.DefaultIfEmpty(0).Max(),
                category.PredictedLabel, category.Score.DefaultIfEmpty(0).Max());
        }
    }
}
