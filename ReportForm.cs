using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BookNest
{
    public partial class ReportForm : Form
    {
        public ReportForm()
        {
            InitializeComponent();
        }

        
        private void ReportForm_Load(object sender, EventArgs e)
        {
            
        }

        private void bookRepBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = "BooksReport.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var books = DatabaseHelper.GetAllBooks();
                List<string> lines = new List<string> { "Title,Author,Genre" };
                lines.AddRange(books.Select(b => $"{b.Title},{b.Author},{b.Genre}"));
                File.WriteAllLines(sfd.FileName, lines);
                MessageBox.Show("Books report exported successfully.");
            }
        }

        private void userRepBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = "UsersReport.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var users = DatabaseHelper.GetAllUsers();
                List<string> lines = new List<string> { "UserID,Username,Email,ContactNo,Role" };
                lines.AddRange(users.Select(u => $"{u.UserID},{u.Username},{u.Email},{u.ContactNo},{u.Role}"));
                File.WriteAllLines(sfd.FileName, lines);
                MessageBox.Show("Users report exported successfully.");
            }
        }

        private void feedbackBtn_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV Files|*.csv",
                FileName = "FeedbacksReport.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var feedbacks = DatabaseHelper.GetAllFeedbacks();
                List<string> lines = new List<string> { "FeedbackID,Username,Message,SubmittedAt" };

                foreach (var f in feedbacks)
                {
                    string message = f.Message.Replace(",", " ");  // Avoid CSV breaking
                    lines.Add($"{f.FeedbackID},{f.Username},{message},{f.SubmittedAt}");
                }

                File.WriteAllLines(sfd.FileName, lines);
                MessageBox.Show("Feedback report exported successfully.");
            }
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin(0, "admin");
            admin.LoadDashboard();
            this.Hide();
        }
    }
}
