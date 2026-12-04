using ImageClassifier.Core.Exceptions;

namespace ImageClassifier.Core.Services;

/// <summary>Görüntü dosyası yolunu kontrol eden yardımcı sınıf.</summary>
public static class ImageFileValidator
{
    public static readonly string[] SupportedExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };

    public static bool IsSupported(string path) =>
        SupportedExtensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase);

    /// <summary>Dosya yoksa veya desteklenmiyorsa <see cref="InvalidImageException"/> fırlatır.</summary>
    public static void EnsureValid(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            throw new InvalidImageException("Bir görüntü dosyası seçilmedi.");

        if (!File.Exists(path))
            throw new InvalidImageException($"Görüntü dosyası bulunamadı: {path}");

        if (!IsSupported(path))
            throw new InvalidImageException(
                $"Desteklenmeyen dosya türü: {Path.GetExtension(path)}\nDesteklenenler: {string.Join(", ", SupportedExtensions)}");
    }
}
