namespace ImageClassifier.Core.Models;

/// <summary>Eğitim sonrası ölçümler ve özet bilgiler (README ve arayüz için).</summary>
public sealed record TrainingResult(
    IReadOnlyList<string> Labels,
    int TrainCount,
    int TestCount,
    double MicroAccuracy,
    double MacroAccuracy,
    double LogLoss,
    TimeSpan Duration,
    string ModelPath);
