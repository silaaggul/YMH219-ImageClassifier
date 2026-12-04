namespace ImageClassifier.Core.Exceptions;

/// <summary>Uygulamaya özgü tüm hataların taban sınıfı. Arayüz yalnızca bu türü yakalayıp kullanıcıya gösterir.</summary>
public class ImageClassifierException : Exception
{
    public ImageClassifierException(string message) : base(message) { }
    public ImageClassifierException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Model dosyası (model.zip) bulunamadığında fırlatılır.</summary>
public sealed class ModelNotFoundException : ImageClassifierException
{
    public string ModelPath { get; }
    public ModelNotFoundException(string modelPath)
        : base($"Model dosyası bulunamadı: {modelPath}\nÖnce 'Modeli Eğit' düğmesiyle modeli eğitin.")
        => ModelPath = modelPath;
}

/// <summary>Model dosyası var ama yüklenemiyorsa (bozuk / uyumsuz) fırlatılır.</summary>
public sealed class ModelLoadException : ImageClassifierException
{
    public ModelLoadException(string modelPath, Exception inner)
        : base($"Model yüklenemedi: {modelPath}\nDosya bozuk veya uyumsuz olabilir; modeli yeniden eğitin.", inner) { }
}

/// <summary>Seçilen görüntü dosyası yok, desteklenmiyor ya da okunamıyorsa fırlatılır.</summary>
public sealed class InvalidImageException : ImageClassifierException
{
    public InvalidImageException(string message) : base(message) { }
    public InvalidImageException(string message, Exception inner) : base(message, inner) { }
}

/// <summary>Veri seti klasörü eksik/yetersizse fırlatılır.</summary>
public sealed class DatasetException : ImageClassifierException
{
    public DatasetException(string message) : base(message) { }
}

/// <summary>Model henüz yüklenmeden tahmin istenirse fırlatılır.</summary>
public sealed class ModelNotLoadedException : ImageClassifierException
{
    public ModelNotLoadedException()
        : base("Model yüklü değil. Önce modeli eğitin veya yükleyin.") { }
}
