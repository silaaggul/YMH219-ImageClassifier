namespace ImageClassifier.App;

/// <summary>
/// Model ve veri seti yollarını bulur. Uygulama bin/Debug/... içinden çalışsa bile
/// üst klasörlere bakarak "Data/Dataset" klasörünün bulunduğu depo kökünü bulur.
/// </summary>
internal static class AppPaths
{
    private static readonly Lazy<string> _root = new(FindRoot);

    public static string RootDirectory => _root.Value;
    public static string ModelPath => Path.Combine(RootDirectory, "Model", "model.zip");

    public static string? FindDatasetDirectory()
    {
        var path = Path.Combine(RootDirectory, "Data", "Dataset");
        return Directory.Exists(path) ? path : null;
    }

    private static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (Directory.Exists(Path.Combine(dir.FullName, "Data", "Dataset")))
                return dir.FullName;
            dir = dir.Parent;
        }
        return AppContext.BaseDirectory;
    }
}
