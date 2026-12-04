using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core.Services;

/// <summary>Kaydedilmiş modeli yükler ve verilen görüntü için tahmin (Predict) üretir.</summary>
public sealed class ImageClassifierService : IDisposable
{
    private readonly MLContext _mlContext = new(seed: 219);
    private readonly object _lock = new();
    private PredictionEngine<ImageData, ImagePrediction>? _engine;
    private string[] _labels = Array.Empty<string>();

    public bool IsModelLoaded => _engine is not null;
    public IReadOnlyList<string> Labels => _labels;

    /// <summary>Model dosyasını yükler. Dosya yoksa <see cref="ModelNotFoundException"/>, bozuksa <see cref="ModelLoadException"/> fırlatır.</summary>
    public void LoadModel(string modelPath)
    {
        if (string.IsNullOrWhiteSpace(modelPath) || !File.Exists(modelPath))
            throw new ModelNotFoundException(modelPath);

        try
        {
            var model = _mlContext.Model.Load(modelPath, out _);
            var engine = _mlContext.Model.CreatePredictionEngine<ImageData, ImagePrediction>(model);
            var labels = ReadLabels(engine);

            lock (_lock)
            {
                _engine?.Dispose();
                _engine = engine;
                _labels = labels;
            }
        }
        catch (Exception ex) when (ex is not ImageClassifierException)
        {
            throw new ModelLoadException(modelPath, ex);
        }
    }

    /// <summary>Tek bir görüntü için sınıfı ve güven skorunu (olasılık) döndürür.</summary>
    public PredictionResult Predict(string imagePath)
    {
        ImageFileValidator.EnsureValid(imagePath);

        lock (_lock)
        {
            if (_engine is null) throw new ModelNotLoadedException();

            ImagePrediction prediction;
            try
            {
                prediction = _engine.Predict(new ImageData { ImagePath = Path.GetFullPath(imagePath) });
            }
            catch (Exception ex)
            {
                throw new InvalidImageException(
                    $"Görüntü işlenemedi (dosya bozuk olabilir): {Path.GetFileName(imagePath)}", ex);
            }

            var scores = prediction.Score
                .Select((p, i) => new ClassScore(i < _labels.Length ? _labels[i] : $"Sınıf {i}", p))
                .OrderByDescending(s => s.Probability)
                .ToList();

            var confidence = scores.Count > 0 ? scores[0].Probability : 0f;
            return new PredictionResult(Path.GetFullPath(imagePath), prediction.PredictedLabel, confidence, scores);
        }
    }

    /// <summary>Bir klasördeki tüm desteklenen görüntüleri tahmin eder. Okunamayan dosyalar <paramref name="errors"/> listesine yazılır.</summary>
    public IReadOnlyList<PredictionResult> PredictFolder(string folderPath, out IReadOnlyList<string> errors, IProgress<int>? progress = null)
    {
        if (string.IsNullOrWhiteSpace(folderPath) || !Directory.Exists(folderPath))
            throw new InvalidImageException($"Klasör bulunamadı: {folderPath}");

        var files = Directory.GetFiles(folderPath).Where(ImageFileValidator.IsSupported)
                             .OrderBy(f => f, StringComparer.OrdinalIgnoreCase).ToList();
        if (files.Count == 0)
            throw new InvalidImageException("Seçilen klasörde desteklenen görüntü (png, jpg, jpeg, bmp) bulunamadı.");

        var results = new List<PredictionResult>();
        var errorList = new List<string>();
        for (var i = 0; i < files.Count; i++)
        {
            try { results.Add(Predict(files[i])); }
            catch (InvalidImageException ex) { errorList.Add($"{Path.GetFileName(files[i])}: {ex.Message}"); }
            progress?.Report((i + 1) * 100 / files.Count);
        }

        errors = errorList;
        return results;
    }

    private static string[] ReadLabels(PredictionEngine<ImageData, ImagePrediction> engine)
    {
        try
        {
            var buffer = default(VBuffer<ReadOnlyMemory<char>>);
            engine.OutputSchema["Score"].Annotations.GetValue("SlotNames", ref buffer);
            return buffer.DenseValues().Select(l => l.ToString()).ToArray();
        }
        catch
        {
            return Array.Empty<string>(); // etiket adları okunamazsa "Sınıf N" olarak gösterilir
        }
    }

    public void Dispose()
    {
        lock (_lock)
        {
            _engine?.Dispose();
            _engine = null;
        }
    }
}
