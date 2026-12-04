namespace ImageClassifier.Core.Models;

/// <summary>Tek bir sınıfın olasılığı.</summary>
public sealed record ClassScore(string Label, float Probability);

/// <summary>Arayüzün kullandığı, okunması kolay tahmin sonucu.</summary>
public sealed record PredictionResult(
    string ImagePath,
    string PredictedLabel,
    float Confidence,
    IReadOnlyList<ClassScore> AllScores);
