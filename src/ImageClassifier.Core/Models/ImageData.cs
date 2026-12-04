namespace ImageClassifier.Core.Models;

/// <summary>Modele giren satır: görüntü dosyasının yolu ve (eğitimde) etiketi.</summary>
public sealed class ImageData
{
    public string ImagePath { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
}
