using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Services;

namespace ImageClassifier.App;

/// <summary>
/// Arayüz açmadan modeli eğitir: <c>ImageClassifier.exe --train</c>.
/// Çıktılar depo kökündeki train-log.txt dosyasına yazılır (CI için). Başarıda 0, hatada 1 döner.
/// </summary>
internal static class HeadlessTrainer
{
    private sealed class FileProgress(string logPath) : IProgress<string>
    {
        public void Report(string value) => File.AppendAllText(logPath, value + Environment.NewLine);
    }

    public static int Run()
    {
        var log = Path.Combine(AppPaths.RootDirectory, "train-log.txt");
        File.WriteAllText(log, string.Empty);
        try
        {
            var dataset = AppPaths.FindDatasetDirectory() ?? throw new DatasetException("Veri seti klasörü bulunamadı.");
            var result = new ModelTrainer().Train(dataset, AppPaths.ModelPath, new FileProgress(log));

            File.AppendAllText(log,
                $"Kategoriler: {string.Join(", ", result.Labels)}{Environment.NewLine}" +
                $"Egitim/Test goruntu sayisi: {result.TrainCount} / {result.TestCount}{Environment.NewLine}" +
                $"MicroAccuracy: {result.MicroAccuracy:P1}{Environment.NewLine}" +
                $"MacroAccuracy: {result.MacroAccuracy:P1}{Environment.NewLine}" +
                $"LogLoss: {result.LogLoss:F3}{Environment.NewLine}" +
                $"Sure: {result.Duration.TotalSeconds:F0} sn{Environment.NewLine}");
            return 0;
        }
        catch (Exception ex)
        {
            File.AppendAllText(log, "HATA: " + ex + Environment.NewLine);
            return 1;
        }
    }
}
