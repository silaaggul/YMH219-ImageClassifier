namespace ImageClassifier.App;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        topPanel = new FlowLayoutPanel();
        btnSelectImage = new Button();
        btnBatch = new Button();
        btnSaveCsv = new Button();
        btnTrain = new Button();
        statusStrip = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        progressBar = new ToolStripProgressBar();
        layout = new TableLayoutPanel();
        grpImage = new GroupBox();
        pictureBox = new PictureBox();
        tabs = new TabControl();
        tabSingle = new TabPage();
        lblPredicted = new Label();
        lblConfidence = new Label();
        confidenceBar = new ProgressBar();
        lvScores = new ListView();
        colClass = new ColumnHeader();
        colProb = new ColumnHeader();
        tabBatch = new TabPage();
        lvBatch = new ListView();
        colFile = new ColumnHeader();
        colBatchClass = new ColumnHeader();
        colBatchConf = new ColumnHeader();
        topPanel.SuspendLayout();
        statusStrip.SuspendLayout();
        layout.SuspendLayout();
        grpImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
        tabs.SuspendLayout();
        tabSingle.SuspendLayout();
        tabBatch.SuspendLayout();
        SuspendLayout();

        // topPanel
        topPanel.Dock = DockStyle.Top;
        topPanel.Height = 56;
        topPanel.Padding = new Padding(8, 10, 8, 6);
        topPanel.Controls.Add(btnSelectImage);
        topPanel.Controls.Add(btnBatch);
        topPanel.Controls.Add(btnSaveCsv);
        topPanel.Controls.Add(btnTrain);

        // buttons
        btnSelectImage.Text = "Görüntü Seç...";
        btnSelectImage.AutoSize = true;
        btnSelectImage.Padding = new Padding(8, 2, 8, 2);
        btnSelectImage.Click += btnSelectImage_Click;

        btnBatch.Text = "Klasörü Toplu Tahmin Et...";
        btnBatch.AutoSize = true;
        btnBatch.Padding = new Padding(8, 2, 8, 2);
        btnBatch.Click += btnBatch_Click;

        btnSaveCsv.Text = "Sonuçları CSV Kaydet...";
        btnSaveCsv.AutoSize = true;
        btnSaveCsv.Padding = new Padding(8, 2, 8, 2);
        btnSaveCsv.Enabled = false;
        btnSaveCsv.Click += btnSaveCsv_Click;

        btnTrain.Text = "Modeli Eğit";
        btnTrain.AutoSize = true;
        btnTrain.Padding = new Padding(8, 2, 8, 2);
        btnTrain.Click += btnTrain_Click;

        // statusStrip
        statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus, progressBar });
        lblStatus.Text = "Hazır.";
        lblStatus.Spring = true;
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        progressBar.Visible = false;
        progressBar.Size = new Size(160, 16);

        // layout
        layout.Dock = DockStyle.Fill;
        layout.ColumnCount = 2;
        layout.RowCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.Padding = new Padding(8);
        layout.Controls.Add(grpImage, 0, 0);
        layout.Controls.Add(tabs, 1, 0);

        // grpImage + pictureBox
        grpImage.Text = "Seçilen Görüntü";
        grpImage.Dock = DockStyle.Fill;
        grpImage.Padding = new Padding(8);
        grpImage.Controls.Add(pictureBox);

        pictureBox.Dock = DockStyle.Fill;
        pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBox.BorderStyle = BorderStyle.FixedSingle;
        pictureBox.BackColor = SystemColors.ControlLight;

        // tabs
        tabs.Dock = DockStyle.Fill;
        tabs.Controls.Add(tabSingle);
        tabs.Controls.Add(tabBatch);

        // tabSingle
        tabSingle.Text = "Tahmin Sonucu";
        tabSingle.Padding = new Padding(10);
        tabSingle.Controls.Add(lvScores);
        tabSingle.Controls.Add(confidenceBar);
        tabSingle.Controls.Add(lblConfidence);
        tabSingle.Controls.Add(lblPredicted);

        lblPredicted.Dock = DockStyle.Top;
        lblPredicted.Height = 48;
        lblPredicted.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblPredicted.Text = "Tahmin: -";
        lblPredicted.TextAlign = ContentAlignment.MiddleLeft;

        lblConfidence.Dock = DockStyle.Top;
        lblConfidence.Height = 30;
        lblConfidence.Font = new Font("Segoe UI", 12F);
        lblConfidence.Text = "Güven skoru: -";
        lblConfidence.TextAlign = ContentAlignment.MiddleLeft;

        confidenceBar.Dock = DockStyle.Top;
        confidenceBar.Height = 22;
        confidenceBar.Minimum = 0;
        confidenceBar.Maximum = 100;

        lvScores.Dock = DockStyle.Fill;
        lvScores.View = View.Details;
        lvScores.FullRowSelect = true;
        lvScores.GridLines = true;
        lvScores.Columns.AddRange(new ColumnHeader[] { colClass, colProb });
        colClass.Text = "Sınıf";
        colClass.Width = 150;
        colProb.Text = "Olasılık";
        colProb.Width = 110;

        // tabBatch
        tabBatch.Text = "Toplu Tahmin";
        tabBatch.Padding = new Padding(10);
        tabBatch.Controls.Add(lvBatch);

        lvBatch.Dock = DockStyle.Fill;
        lvBatch.View = View.Details;
        lvBatch.FullRowSelect = true;
        lvBatch.GridLines = true;
        lvBatch.HideSelection = false;
        lvBatch.Columns.AddRange(new ColumnHeader[] { colFile, colBatchClass, colBatchConf });
        lvBatch.SelectedIndexChanged += lvBatch_SelectedIndexChanged;
        colFile.Text = "Dosya";
        colFile.Width = 170;
        colBatchClass.Text = "Sınıf";
        colBatchClass.Width = 90;
        colBatchConf.Text = "Güven";
        colBatchConf.Width = 70;

        // MainForm
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(940, 600);
        MinimumSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ML.NET Görüntü Sınıflandırıcı - YMH219";
        Controls.Add(layout);
        Controls.Add(topPanel);
        Controls.Add(statusStrip);
        Load += MainForm_Load;
        FormClosed += MainForm_FormClosed;

        topPanel.ResumeLayout(false);
        topPanel.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        layout.ResumeLayout(false);
        grpImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
        tabs.ResumeLayout(false);
        tabSingle.ResumeLayout(false);
        tabBatch.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private FlowLayoutPanel topPanel = null!;
    private Button btnSelectImage = null!;
    private Button btnBatch = null!;
    private Button btnSaveCsv = null!;
    private Button btnTrain = null!;
    private StatusStrip statusStrip = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolStripProgressBar progressBar = null!;
    private TableLayoutPanel layout = null!;
    private GroupBox grpImage = null!;
    private PictureBox pictureBox = null!;
    private TabControl tabs = null!;
    private TabPage tabSingle = null!;
    private Label lblPredicted = null!;
    private Label lblConfidence = null!;
    private ProgressBar confidenceBar = null!;
    private ListView lvScores = null!;
    private ColumnHeader colClass = null!;
    private ColumnHeader colProb = null!;
    private TabPage tabBatch = null!;
    private ListView lvBatch = null!;
    private ColumnHeader colFile = null!;
    private ColumnHeader colBatchClass = null!;
    private ColumnHeader colBatchConf = null!;
}
