namespace ImageClassifier.App;

static class Program
{
    /// <summary>
    /// Normal açılış: arayüz. Ek modlar (CI için):
    /// <c>--train</c> arayüzsüz model eğitimi, <c>--screenshots &lt;klasör&gt;</c> otomatik demo + ekran görüntüsü.
    /// </summary>
    [STAThread]
    static int Main(string[] args)
    {
        if (args.Contains("--train")) return HeadlessTrainer.Run();

        string? screenshotsDir = null;
        var index = Array.IndexOf(args, "--screenshots");
        if (index >= 0 && index + 1 < args.Length) screenshotsDir = Path.GetFullPath(args[index + 1]);

        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(screenshotsDir));
        return Environment.ExitCode;
    }
}
