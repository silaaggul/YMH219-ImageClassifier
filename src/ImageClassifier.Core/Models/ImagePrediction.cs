using Microsoft.ML.Data;

namespace ImageClassifier.Core.Models;

/// <summary>Modelden çıkan ham sonuç: tahmin edilen etiket ve her sınıfın olasılığı.</summary>
public sealed class ImagePrediction
{
    [ColumnName("PredictedLabelText")]
    public string PredictedLabel { get; set; } = string.Empty;

    [ColumnName("Score")]
    public float[] Score { get; set; } = Array.Empty<float>();
}
