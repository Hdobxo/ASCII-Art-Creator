using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace AsciiArtGenerator
{
    // =====================================================================
    // ENTRY POINT
    // =====================================================================
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    // =====================================================================
    // MAIN FORM  (designer code is inlined below)
    // =====================================================================
    public partial class MainForm : Form
    {
        private const string DefaultRamp = "@%#*+=-:. ";

        // ---- controls ----
        private PictureBox _preview;
        private TextBox _asciiBox;
        private Button _loadButton;
        private Button _generateButton;
        private Button _saveButton;
        private NumericUpDown _widthInput;
        private TextBox _rampInput;
        private SplitContainer _split;
        private FlowLayoutPanel topBar;
        private Label widthLabel;
        private Label rampLabel;
        private TableLayoutPanel root;

        private Bitmap? _image;

        public MainForm()
        {
            InitializeComponent();
            FormClosed += (_, _) => _image?.Dispose();
        }

        // ------------------------------------------------- InitializeComponent
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._preview = new PictureBox();
            this._asciiBox = new TextBox();
            this._loadButton = new Button();
            this._generateButton = new Button();
            this._saveButton = new Button();
            this._widthInput = new NumericUpDown();
            this._rampInput = new TextBox();
            this._split = new SplitContainer();
            this.topBar = new FlowLayoutPanel();
            this.widthLabel = new Label();
            this.rampLabel = new Label();
            this.root = new TableLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)(this._preview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._widthInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
            this._split.Panel1.SuspendLayout();
            this._split.Panel2.SuspendLayout();
            this._split.SuspendLayout();
            this.topBar.SuspendLayout();
            this.root.SuspendLayout();
            this.SuspendLayout();

            // _loadButton
            this._loadButton.AutoSize = true;
            this._loadButton.Margin = new Padding(0, 0, 8, 0);
            this._loadButton.Padding = new Padding(8, 3, 8, 3);
            this._loadButton.Text = "Load Image…";
            this._loadButton.Click += this.OnLoadImageClicked;

            // _generateButton
            this._generateButton.AutoSize = true;
            this._generateButton.Enabled = false;
            this._generateButton.Margin = new Padding(0, 0, 8, 0);
            this._generateButton.Padding = new Padding(8, 3, 8, 3);
            this._generateButton.Text = "Generate ASCII";
            this._generateButton.Click += this.OnGenerateClicked;

            // _saveButton
            this._saveButton.AutoSize = true;
            this._saveButton.Enabled = false;
            this._saveButton.Margin = new Padding(0, 0, 8, 0);
            this._saveButton.Padding = new Padding(8, 3, 8, 3);
            this._saveButton.Text = "Save ASCII…";
            this._saveButton.Click += this.OnSaveClicked;

            // widthLabel
            this.widthLabel.AutoSize = true;
            this.widthLabel.Margin = new Padding(14, 9, 4, 0);
            this.widthLabel.Text = "Width (chars):";

            // _widthInput
            this._widthInput.Margin = new Padding(0, 3, 8, 0);
            this._widthInput.Maximum = 500;
            this._widthInput.Minimum = 20;
            this._widthInput.Value = 120;
            this._widthInput.Width = 60;

            // rampLabel
            this.rampLabel.AutoSize = true;
            this.rampLabel.Margin = new Padding(8, 9, 4, 0);
            this.rampLabel.Text = "Charset (dark → light):";

            // _rampInput
            this._rampInput.Margin = new Padding(0, 3, 8, 0);
            this._rampInput.Text = "@%#*+=-:. ";
            this._rampInput.Width = 140;

            // topBar
            this.topBar.AutoSize = true;
            this.topBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.topBar.Dock = DockStyle.Fill;
            this.topBar.FlowDirection = FlowDirection.LeftToRight;
            this.topBar.Padding = new Padding(8);
            this.topBar.WrapContents = false;
            this.topBar.Controls.Add(this._loadButton);
            this.topBar.Controls.Add(this._generateButton);
            this.topBar.Controls.Add(this._saveButton);
            this.topBar.Controls.Add(this.widthLabel);
            this.topBar.Controls.Add(this._widthInput);
            this.topBar.Controls.Add(this.rampLabel);
            this.topBar.Controls.Add(this._rampInput);

            // _preview
            this._preview.BackColor = Color.FromArgb(45, 45, 48);
            this._preview.Dock = DockStyle.Fill;
            this._preview.SizeMode = PictureBoxSizeMode.Zoom;

            // _asciiBox
            this._asciiBox.BackColor = Color.White;
            this._asciiBox.BorderStyle = BorderStyle.FixedSingle;
            this._asciiBox.Dock = DockStyle.Fill;
            this._asciiBox.Font = new Font("Consolas", 7F, FontStyle.Regular, GraphicsUnit.Point);
            this._asciiBox.ForeColor = Color.Black;
            this._asciiBox.Multiline = true;
            this._asciiBox.ReadOnly = true;
            this._asciiBox.ScrollBars = ScrollBars.Both;
            this._asciiBox.WordWrap = false;

            // _split
            this._split.Dock = DockStyle.Fill;
            this._split.Orientation = Orientation.Vertical;
            this._split.SplitterDistance = 460;
            this._split.Panel1.Controls.Add(this._preview);
            this._split.Panel2.Controls.Add(this._asciiBox);

            // root
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.root.Dock = DockStyle.Fill;
            this.root.RowCount = 2;
            this.root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            this.root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.root.Controls.Add(this.topBar, 0, 0);
            this.root.Controls.Add(this._split, 0, 1);

            // MainForm
            this.AcceptButton = this._generateButton;
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(1024, 680);
            this.Controls.Add(this.root);
            this.KeyPreview = true;
            this.MinimumSize = new Size(760, 480);
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "ASCII Art Generator";

            ((System.ComponentModel.ISupportInitialize)(this._preview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._widthInput)).EndInit();
            this._split.Panel1.ResumeLayout(false);
            this._split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
            this._split.ResumeLayout(false);
            this.topBar.ResumeLayout(false);
            this.topBar.PerformLayout();
            this.root.ResumeLayout(false);
            this.root.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        // ------------------------------------------------------------ Load
        private void OnLoadImageClicked(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Choose an image",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif;*.tif;*.tiff|All files|*.*"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var fs = new FileStream(dlg.FileName, FileMode.Open, FileAccess.Read);
                using var tmp = Image.FromStream(fs);
                var newImage = new Bitmap(tmp);

                _image?.Dispose();
                _image = newImage;

                _preview.Image = _image;
                _asciiBox.Clear();

                _generateButton.Enabled = true;
                _saveButton.Enabled = false;

                Text = "ASCII Art Generator — " + Path.GetFileName(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not load the image:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -------------------------------------------------------- Generate
        private void OnGenerateClicked(object? sender, EventArgs e)
        {
            if (_image is null) return;

            string ramp = string.IsNullOrEmpty(_rampInput.Text) ? DefaultRamp : _rampInput.Text;

            try
            {
                Cursor = Cursors.WaitCursor;
                _generateButton.Enabled = false;

                _asciiBox.Text = ConvertToAscii(_image, (int)_widthInput.Value, ramp);
                _saveButton.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not generate ASCII art:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _generateButton.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // ------------------------------------------------------------ Save
        private void OnSaveClicked(object? sender, EventArgs e)
        {
            if (_asciiBox.TextLength == 0) return;

            using var dlg = new SaveFileDialog
            {
                Title = "Save ASCII art",
                Filter = "Text file|*.txt|All files|*.*",
                FileName = "ascii-art.txt"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try { File.WriteAllText(dlg.FileName, _asciiBox.Text, Encoding.UTF8); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Could not save the file:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------------------------------------------------- ASCII engine
        private static string ConvertToAscii(Bitmap source, int targetWidth, string ramp)
        {
            const double CharAspect = 0.5;

            double aspect = (double)source.Height / source.Width;
            int targetHeight = Math.Max(1, (int)Math.Round(targetWidth * aspect * CharAspect));

            using Bitmap resized = ResizeOnWhite(source, targetWidth, targetHeight);

            var sb = new StringBuilder(targetWidth * targetHeight + targetHeight);
            var rect = new Rectangle(0, 0, targetWidth, targetHeight);

            BitmapData data = resized.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                int stride = data.Stride;
                byte[] buffer = new byte[stride * targetHeight];
                Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                int lastIndex = ramp.Length - 1;

                for (int y = 0; y < targetHeight; y++)
                {
                    int rowStart = y * stride;
                    for (int x = 0; x < targetWidth; x++)
                    {
                        int i = rowStart + x * 4;
                        byte b = buffer[i], g = buffer[i + 1], r = buffer[i + 2];

                        double luminance = 0.299 * r + 0.587 * g + 0.114 * b;

                        int idx = (int)(luminance / 255.0 * lastIndex);
                        if (idx < 0) idx = 0;
                        else if (idx > lastIndex) idx = lastIndex;

                        sb.Append(ramp[idx]);
                    }
                    sb.AppendLine();
                }
            }
            finally { resized.UnlockBits(data); }

            return sb.ToString();
        }

        private static Bitmap ResizeOnWhite(Bitmap source, int width, int height)
        {
            var result = new Bitmap(width, height, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(result);

            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.DrawImage(source, new Rectangle(0, 0, width, height));

            return result;
        }
    }
}