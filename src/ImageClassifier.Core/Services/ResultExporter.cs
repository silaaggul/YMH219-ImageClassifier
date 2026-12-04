using System.Globalization;
using System.Text;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;

namespace ImageClassifier.Core.Services;

/// <summary>Tahmin sonuçlarını CSV dosyasına kaydeder.</summary>
public static class ResultExporter
{
    public static void SaveCsv(IEnumerable<PredictionResult> results, string filePath)
    {
        var list = results.ToList();
        if (list.Count == 0)
            throw new ImageClassifierException("Kaydedilecek tahmin sonucu yok.");

        var sb = new StringBuilder();
        sb.AppendLine("Dosya,TahminEdilenSinif,GuvenSkoru,TumSkorlar");
        foreach (var r in list)
        {
            var all = string.Join(" | ", r.AllScores.Select(s =>
                $"{s.Label}={s.Probability.ToString("P1", CultureInfo.InvariantCulture)}"));
            sb.AppendLine(string.Join(",",
                Escape(Path.GetFileName(r.ImagePath)),
                Escape(r.PredictedLabel),
                r.Confidence.ToString("0.0000", CultureInfo.InvariantCulture),
                Escape(all)));
        }

        try
        {
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new ImageClassifierException("CSV dosyası yazılamadı: " + ex.Message, ex);
        }
    }

    private static string Escape(string value) =>
        value.Contains(',') || value.Contains('"') || value.Contains('\n')
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
}
