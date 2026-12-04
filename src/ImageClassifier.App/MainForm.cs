using System.ComponentModel;
using System.Drawing.Imaging;
using ImageClassifier.Core.Exceptions;
using ImageClassifier.Core.Models;
using ImageClassifier.Core.Services;

namespace ImageClassifier.App;

/// <summary>Ana pencere: görüntü seçme, önizleme (PictureBox), tahmin ve sonuçların gösterimi.</summary>
public partial class MainForm : Form
{
    private readonly ImageClassifierService _classifier = new();
    private readonly ModelTrainer _trainer = new();
    private IReadOnlyList<PredictionResult> _batchResults = Array.Empty<PredictionResult>();

    private readonly string? _screenshotsDir;

    /// <param name="screenshotsDir">Doluysa uygulama otomatik demo yapar, ekran görüntülerini bu klasöre kaydeder ve kapanır (CI için).</param>
    public MainForm(string? screenshotsDir = null)
    {
        InitializeComponent();
        _screenshotsDir = screenshotsDir;
        Shown += MainForm_Shown;
    }

    // ---------- Başlangıç / kapanış ----------

    private void MainForm_Load(object? sender, EventArgs e)
    {
        try
        {
            _classifier.LoadModel(AppPaths.ModelPath);
            SetStatus($"Model yüklendi ({string.Join(", ", _classifier.Labels)}). Bir görüntü seçebilirsiniz.");
        }
        catch (ModelNotFoundException)
        {
            SetStatus("Model bulunamadı. Önce 'Modeli Eğit' düğmesine basın.");
        }
        catch (ImageClassifierException ex)
        {
            ShowError(ex.Message);
            SetStatus("Model yüklenemedi.");
        }
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        pictureBox.Image?.Dispose();
        _classifier.Dispose();
    }

    // ---------- Tekil tahmin ----------

    private void btnSelectImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Sınıflandırılacak görüntüyü seçin",
            Filter = "Görüntü dosyaları|*.png;*.jpg;*.jpeg;*.bmp|Tüm dosyalar|*.*",
            CheckFileExists = false // dosya yoksa kendi hata yönetimimiz çalışsın
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        PredictAndShow(dialog.FileName);
    }

    private void PredictAndShow(string path)
    {
        try
        {
            ImageFileValidator.EnsureValid(path);
            ShowPreview(path);
            var result = _classifier.Predict(path);
            ShowResult(result);
            tabs.SelectedTab = tabSingle;
            SetStatus($"{Path.GetFileName(path)} → {result.PredictedLabel} ({result.Confidence:P1})");
        }
        catch (ModelNotLoadedException ex)
        {
            ShowError(ex.Message);
        }
        catch (ImageClassifierException ex)
        {
            ClearResult();
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ClearResult();
            ShowError("Beklenmeyen bir hata oluştu: " + ex.Message);
        }
    }

    private void ShowPreview(string path)
    {
        try
        {
            // Dosyayı kilitlememek için kopya bir Bitmap kullanılır.
            using var source = new Bitmap(path);
            var copy = new Bitmap(source);
            pictureBox.Image?.Dispose();
            pictureBox.Image = copy;
        }
        catch (Exception ex) when (ex is ArgumentException or OutOfMemoryException or IOException)
        {
            throw new InvalidImageException($"Dosya geçerli bir görüntü değil: {Path.GetFileName(path)}", ex);
        }
    }

    private void ShowResult(PredictionResult result)
    {
        lblPredicted.Text = $"Tahmin: {result.PredictedLabel}";
        lblConfidence.Text = $"Güven skoru: {result.Confidence:P1}";
        confidenceBar.Value = Math.Clamp((int)Math.Round(result.Confidence * 100), 0, 100);

        lvScores.BeginUpdate();
        lvScores.Items.Clear();
        foreach (var score in result.AllScores)
            lvScores.Items.Add(new ListViewItem(new[] { score.Label, score.Probability.ToString("P1") }));
        lvScores.EndUpdate();
    }

    private void ClearResult()
    {
        lblPredicted.Text = "Tahmin: -";
        lblConfidence.Text = "Güven skoru: -";
        confidenceBar.Value = 0;
        lvScores.Items.Clear();
    }

    // ---------- Toplu tahmin ----------

    private async void btnBatch_Click(object? sender, EventArgs e)
    {
        if (!_classifier.IsModelLoaded)
        {
            ShowError(new ModelNotLoadedException().Message);
            return;
        }

        using var dialog = new FolderBrowserDialog { Description = "Görüntülerin bulunduğu klasörü seçin" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        await RunBatchAsync(dialog.SelectedPath);
    }

    private async Task RunBatchAsync(string folder)
    {
        SetBusy(true, "Klasördeki görüntüler tahmin ediliyor...", determinate: true);
        var progress = new Progress<int>(p => progressBar.Value = Math.Clamp(p, 0, 100));
        progressBar.Value = 0;
        try
        {
            IReadOnlyList<string> errors = Array.Empty<string>();
            var results = await Task.Run(() => _classifier.PredictFolder(folder, out errors, progress));

            _batchResults = results;
            FillBatchList(results);
            btnSaveCsv.Enabled = results.Count > 0;
            tabs.SelectedTab = tabBatch;
            SetStatus($"{results.Count} görüntü tahmin edildi, {errors.Count} dosya atlandı.");

            if (errors.Count > 0)
                MessageBox.Show(this, "Atlanan dosyalar:\n\n" + string.Join("\n", errors.Take(10)),
                    "Bazı dosyalar işlenemedi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ImageClassifierException ex)
        {
            ShowError(ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Beklenmeyen bir hata oluştu: " + ex.Message);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void FillBatchList(IReadOnlyList<PredictionResult> results)
    {
        lvBatch.BeginUpdate();
        lvBatch.Items.Clear();
        foreach (var r in results)
        {
            var item = new ListViewItem(new[] { Path.GetFileName(r.ImagePath), r.PredictedLabel, r.Confidence.ToString("P1") })
            {
                Tag = r.ImagePath
            };
            lvBatch.Items.Add(item);
        }
        lvBatch.EndUpdate();
    }

    private void lvBatch_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lvBatch.SelectedItems.Count == 0) return;
        if (lvBatch.SelectedItems[0].Tag is not string path) return;

        try { ShowPreview(path); }
        catch (ImageClassifierException ex) { ShowError(ex.Message); }
    }

    private void btnSaveCsv_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Tahmin sonuçlarını kaydet",
            Filter = "CSV dosyası|*.csv",
            FileName = "tahmin_sonuclari.csv"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            ResultExporter.SaveCsv(_batchResults, dialog.FileName);
            SetStatus($"Sonuçlar kaydedildi: {dialog.FileName}");
        }
        catch (ImageClassifierException ex)
        {
            ShowError(ex.Message);
        }
    }

    // ---------- Eğitim ----------

    private async void btnTrain_Click(object? sender, EventArgs e)
    {
        var datasetDir = AppPaths.FindDatasetDirectory();
        if (datasetDir is null)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Veri seti klasörünü seçin (her alt klasör bir kategori olmalı)"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            datasetDir = dialog.SelectedPath;
        }

        SetBusy(true, "Eğitim başlıyor...");
        var progress = new Progress<string>(SetStatus);
        try
        {
            var modelPath = AppPaths.ModelPath;
            var result = await Task.Run(() => _trainer.Train(datasetDir, modelPath, progress));
            _classifier.LoadModel(result.ModelPath);

            SetStatus("Eğitim tamamlandı. Bir görüntü seçebilirsiniz.");
            MessageBox.Show(this,
                $"Eğitim tamamlandı ({result.Duration.TotalSeconds:F0} sn).\n\n" +
                $"Kategoriler: {string.Join(", ", result.Labels)}\n" +
                $"Eğitim / test görüntü sayısı: {result.TrainCount} / {result.TestCount}\n" +
                $"Doğruluk (MicroAccuracy): {result.MicroAccuracy:P1}\n" +
                $"Doğruluk (MacroAccuracy): {result.MacroAccuracy:P1}\n" +
                $"LogLoss: {result.LogLoss:F3}",
                "Eğitim Sonucu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (ImageClassifierException ex)
        {
            ShowError(ex.Message);
            SetStatus("Eğitim başarısız.");
        }
        catch (Exception ex)
        {
            ShowError("Beklenmeyen bir hata oluştu: " + ex.Message);
            SetStatus("Eğitim başarısız.");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // ---------- Otomatik demo (GitHub Actions / ekran görüntüsü modu) ----------

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        if (_screenshotsDir is null) return;

        // Güvenlik: demo 3 dakikada bitmezse süreci sonlandır.
        var watchdog = new System.Windows.Forms.Timer { Interval = 180_000 };
        watchdog.Tick += (_, _) => Environment.Exit(2);
        watchdog.Start();

        try
        {
            Directory.CreateDirectory(_screenshotsDir);
            if (!_classifier.IsModelLoaded) throw new ModelNotLoadedException();

            var dataset = AppPaths.FindDatasetDirectory() ?? throw new DatasetException("Veri seti klasörü bulunamadı.");
            var categories = Directory.GetDirectories(dataset).OrderBy(d => d, StringComparer.OrdinalIgnoreCase).ToList();
            var sample = Directory.GetFiles(categories[0]).Where(ImageFileValidator.IsSupported).OrderBy(f => f).First();

            PredictAndShow(sample);
            await Task.Delay(1500);
            Capture(Path.Combine(_screenshotsDir, "ekran1.png"));

            await RunBatchAsync(categories[categories.Count > 1 ? 1 : 0]);
            if (lvBatch.Items.Count > 0) lvBatch.Items[0].Selected = true;
            await Task.Delay(1500);
            Capture(Path.Combine(_screenshotsDir, "ekran2.png"));
        }
        catch (Exception ex)
        {
            File.WriteAllText(Path.Combine(_screenshotsDir, "screenshot-error.txt"), ex.ToString());
            Environment.ExitCode = 1;
        }
        finally
        {
            Close();
        }
    }

    private void Capture(string path)
    {
        Activate();
        BringToFront();
        Application.DoEvents();

        using var bitmap = new Bitmap(Width, Height);
        try
        {
            using var g = Graphics.FromImage(bitmap);
            g.CopyFromScreen(Location, Point.Empty, Size); // başlık çubuğu dahil gerçek ekran görüntüsü
        }
        catch (Win32Exception)
        {
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
        }
        bitmap.Save(path, ImageFormat.Png);
    }

    // ---------- Yardımcılar ----------

    private void SetBusy(bool busy, string? status = null, bool determinate = false)
    {
        btnSelectImage.Enabled = !busy;
        btnBatch.Enabled = !busy;
        btnTrain.Enabled = !busy;
        btnSaveCsv.Enabled = !busy && _batchResults.Count > 0;
        progressBar.Style = determinate ? ProgressBarStyle.Continuous : ProgressBarStyle.Marquee;
        progressBar.Visible = busy;
        UseWaitCursor = busy;
        if (status is not null) SetStatus(status);
    }

    private void SetStatus(string message) => lblStatus.Text = message;

    private void ShowError(string message) =>
        MessageBox.Show(this, message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
