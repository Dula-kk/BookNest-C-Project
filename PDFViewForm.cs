using System;
using System.IO;
using System.Windows.Forms;
using PdfiumViewer;

namespace BookNest
{
    public partial class PDFViewForm : Form
    {
        private PdfViewer pdfViewer;
        private readonly string pdfPath;
        private readonly bool isPreview;
        private System.Windows.Forms.Timer previewTimer;

        public bool LoadedOk { get; private set; }

        public PDFViewForm(string path, bool previewMode)
        {

            InitializeComponent();
            pdfPath = path;
            isPreview = previewMode;
            InitializeViewer();
        }

        private void InitializeViewer()
        {
            LoadedOk = false;

            if (!File.Exists(pdfPath))
            {
                MessageBox.Show("PDF file not found:\n" + pdfPath, "Missing PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            PdfDocument document;
            try
            {
                document = PdfDocument.Load(pdfPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to open PDF. The file may be corrupted or not a PDF.\n\n" + ex.Message,
                    "Open PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            pdfViewer = new PdfViewer { Dock = DockStyle.Fill, Document = document };
            Controls.Add(pdfViewer);

            if (isPreview)
            {
                MessageBox.Show("Preview Mode: you can view the first 10 pages.", "Preview");
                previewTimer = new System.Windows.Forms.Timer { Interval = 500 };
                previewTimer.Tick += (_, __) =>
                {
                    int current = pdfViewer.Renderer.Page + 1; // zero-based to one-based
                    if (current > 10)
                    {
                        previewTimer.Stop();
                        MessageBox.Show("Preview limit reached. Subscribe to read the full book.",
                            "Preview Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        pdfViewer.Renderer.Page = 9; // back to page 10
                        previewTimer.Start();
                    }
                };
                previewTimer.Start();
            }

            LoadedOk = true;
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            var login = new LoginForm();
            login.Show();
            Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            
            Close();
        }
    }
}
