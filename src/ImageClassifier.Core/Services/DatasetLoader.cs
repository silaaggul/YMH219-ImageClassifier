using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

/// <summary>
/// Veri seti klasörünü okur. Beklenen yapı: her alt klasör bir kategoridir ve adı etikettir.
/// <code>
/// Dataset/
///   Daire/  *.png
///   Kare/   *.png
///   Ucgen/  *.png
/// </code>
/// </summary>
public sealed class DatasetLoader
{
    public const int MinimumCategoryCount = 2;

    public IReadOnlyList<ImageData> Load(string datasetDirectory)
    {
        if (string.IsNullOrWhiteSpace(datasetDirectory) || !Directory.Exists(datasetDirectory))
            throw new DatasetException($"Veri seti klasörü bulunamadı: {datasetDirectory}");

        var result = new List<ImageData>();
        var categoryCount = 0;

        foreach (var categoryDir in Directory.GetDirectories(datasetDirectory).OrderBy(d => d, StringComparer.OrdinalIgnoreCase))
        {
            var label = Path.GetFileName(categoryDir);
            var files = Directory.GetFiles(categoryDir)
                                 .Where(ImageFileValidator.IsSupported)
                                 .OrderBy(f => f, StringComparer.OrdinalIgnoreCase)
                                 .ToList();
            if (files.Count == 0) continue;

            categoryCount++;
            // Mutlak yol: kayıtlı model, görüntüleri çalışma klasöründen bağımsız olarak yükleyebilsin.
            result.AddRange(files.Select(f => new ImageData { ImagePath = Path.GetFullPath(f), Label = label }));
        }

        if (categoryCount < MinimumCategoryCount)
            throw new DatasetException(
                $"Eğitim için en az {MinimumCategoryCount} kategori (içinde görüntü olan alt klasör) gerekir; bulunan: {categoryCount}.");

        return result;
    }
}
