
using System.Diagnostics;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using Microsoft.ML;

namespace ImageClassifier.Core.Services;

public sealed class ModelTrainer
{
    internal const string LabelKeyColumn = "LabelKey";

    private const int ImageSize = 224;
    private const int Seed = 219;

    private readonly DatasetLoader _datasetLoader = new();

    public TrainingResult Train(
        string datasetDirectory,
        string modelPath,
        IProgress<string>? progress = null)
    {
        var stopwatch = Stopwatch.StartNew();

        progress?.Report("Veri seti okunuyor...");

        var images = _datasetLoader.Load(datasetDirectory);

        progress?.Report($"Veri seti yüklendi: {images.Count} görüntü.");

        var labels = images
            .Select(i => i.Label)
            .Distinct()
            .OrderBy(l => l, StringComparer.OrdinalIgnoreCase)
            .ToList();

        progress?.Report(
            $"Kategoriler belirlendi: {string.Join(", ", labels)}");

        var mlContext = new MLContext(seed: Seed);

        progress?.Report("ML.NET bağlamı oluşturuldu.");

        var data = mlContext.Data.LoadFromEnumerable(images);

        progress?.Report("Görüntü verileri ML.NET tablosuna aktarıldı.");

        var split = mlContext.Data.TrainTestSplit(
            data,
            testFraction: 0.2,
            seed: Seed);

        progress?.Report("Eğitim ve test verileri ayrıldı.");

        progress?.Report("Model eğitim hattı oluşturuluyor...");

        var pipeline = BuildPipeline(mlContext, progress);

        progress?.Report("Model eğitim hattı oluşturuldu.");

        progress?.Report(
            $"Model eğitiliyor ({images.Count} görüntü, {labels.Count} kategori)... Bu işlem birkaç dakika sürebilir.");

        ITransformer model;

        try
        {
            model = pipeline.Fit(split.TrainSet);

            progress?.Report("Model eğitimi başarıyla tamamlandı.");
        }
        catch (Exception ex)
        {
            throw new ImageClassifierException(
                "Model eğitimi sırasında hata oluştu: " + ex.Message,
                ex);
        }

        progress?.Report("Model test verisiyle değerlendiriliyor...");

        var predictions = model.Transform(split.TestSet);

        var metrics = mlContext.MulticlassClassification.Evaluate(
            predictions,
            labelColumnName: LabelKeyColumn);

        progress?.Report("Model kaydediliyor...");

        var directory = Path.GetDirectoryName(
            Path.GetFullPath(modelPath));

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        mlContext.Model.Save(
            model,
            split.TrainSet.Schema,
            modelPath);

        stopwatch.Stop();

        var trainCount = mlContext.Data
            .CreateEnumerable<ImageData>(
                split.TrainSet,
                reuseRowObject: false)
            .Count();

        var testCount = mlContext.Data
            .CreateEnumerable<ImageData>(
                split.TestSet,
                reuseRowObject: false)
            .Count();

        return new TrainingResult(
            labels,
            trainCount,
            testCount,
            metrics.MicroAccuracy,
            metrics.MacroAccuracy,
            metrics.LogLoss,
            stopwatch.Elapsed,
            Path.GetFullPath(modelPath));
    }

    private static IEstimator<ITransformer> BuildPipeline(
        MLContext mlContext,
        IProgress<string>? progress)
    {
        progress?.Report("1. Etiket dönüştürücü hazırlanıyor.");

        IEstimator<ITransformer> pipeline =
            mlContext.Transforms.Conversion.MapValueToKey(
                LabelKeyColumn,
                nameof(ImageData.Label));

        progress?.Report("2. Görüntü yükleme adımı hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.Transforms.LoadImages(
                "ImagePixels",
                string.Empty,
                nameof(ImageData.ImagePath)));

        progress?.Report("3. Görüntü boyutlandırma adımı hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.Transforms.ResizeImages(
                "ImagePixels",
                ImageSize,
                ImageSize));

        progress?.Report("4. Piksel çıkarma adımı hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.Transforms.ExtractPixels("ImagePixels"));

        progress?.Report("5. ResNet18 özellik çıkarıcı hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.Transforms.DnnFeaturizeImage(
                "Embeddings",
                m => m.ModelSelector.ResNet18(
                    mlContext,
                    m.OutputColumn,
                    m.InputColumn),
                "ImagePixels"));

        progress?.Report("6. Sınıflandırıcı hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy(
                labelColumnName: LabelKeyColumn,
                featureColumnName: "Embeddings"));

        progress?.Report("7. Etiket geri dönüştürücü hazırlanıyor.");

        pipeline = pipeline.Append(
            mlContext.Transforms.Conversion.MapKeyToValue(
                "PredictedLabelText",
                "PredictedLabel"));

        return pipeline;
    }
}

