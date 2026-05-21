using System;
using System.IO;
using System.Windows.Forms;

namespace BookNest
{
    public partial class BookPreviewForm : Form
    {
        private readonly int currentUserID;
        private readonly Book currentBook;
        private string userPlan = ""; // "", "Basic", "Pro"

        public BookPreviewForm(int userId, Book book)
        {
            InitializeComponent();
            currentUserID = userId;
            currentBook = book;

            SetupBookInfo();
            LoadSubscriptionStatus();
        }

        private void SetupBookInfo()
        {
            lblTitle.Text =  currentBook.Title;
            lblAuthor.Text = currentBook.Author;
        }

        private void LoadSubscriptionStatus()
        {
            userPlan = DatabaseHelper.GetUserPlan(currentUserID)?.Trim();

            if (string.Equals(userPlan, "Pro", StringComparison.OrdinalIgnoreCase))
            {
                lblStatus.Text = "Pro Plan Active: " +
                                 "Full access + Download";
                lblStatus.ForeColor = System.Drawing.Color.Green;
                btnReadFull.Enabled = true;
                btnDownload.Enabled = true;
            }
            else if (string.Equals(userPlan, "Basic", StringComparison.OrdinalIgnoreCase))
            {
                lblStatus.Text = "Basic Plan Active: " +
                                  "Unlimited reading (No download)";
                lblStatus.ForeColor = System.Drawing.Color.RoyalBlue;
                btnReadFull.Enabled = true;
                btnDownload.Enabled = true;
            }
            else
            {
                lblStatus.Text = "No Subscription: Preview Only";
                lblStatus.ForeColor = System.Drawing.Color.Firebrick;
                btnReadFull.Enabled = true;
                btnDownload.Enabled = true;
            }
        }

        private void btnReadPreview_Click(object sender, EventArgs e)
        {
            if (!File.Exists(currentBook.PDFPath))
            {
                MessageBox.Show("PDF file not found.");
                return;
            }

            var preview = new PDFViewForm(currentBook.PDFPath, true);
            if (preview.LoadedOk) preview.Show();
            else preview.Dispose();
        }
        private void backBtn_Click(object sender, EventArgs e)
        {
            new UserDashboard(currentUserID).Show();
            Hide();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            Hide();
        }

        private void btnReadFull_Click_1(object sender, EventArgs e)
        {
            if (!File.Exists(currentBook.PDFPath))
            {
                MessageBox.Show("PDF file not found.");
                return;
            }

            var plan = DatabaseHelper.GetUserPlan(currentUserID); 

            // If no subscription, prompt user to subscribe
            if (string.IsNullOrEmpty(plan))
            {
                DialogResult result = MessageBox.Show(
                    "You don't have a subscription plan. Would you like to subscribe now?",
                    "Subscription Required",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // Go to subscription form
                    SubscriptionForm subForm = new SubscriptionForm(currentUserID);
                    subForm.Show();
                    this.Hide();
                }
                return;
            }

            // If subscribed, open the full book
            var fullView = new PDFViewForm(currentBook.PDFPath, false);
            if (fullView.LoadedOk)
                fullView.Show();
            else
                fullView.Dispose();
        }

        private void btnDownload_Click_1(object sender, EventArgs e)
        {

            if (!string.Equals(userPlan, "Pro", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("The Basic plan does not include downloads. Upgrade to Pro to download.",
                    "Download Locked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!File.Exists(currentBook.PDFPath))
            {
                MessageBox.Show("PDF file not found.");
                return;
            }

            using (var sfd = new SaveFileDialog
            {
                Filter = "PDF Files|*.pdf",
                FileName = currentBook.Title + ".pdf"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.Copy(currentBook.PDFPath, sfd.FileName, overwrite: true);
                    MessageBox.Show("Book downloaded successfully!");
                }
            }
        }
    }
}
