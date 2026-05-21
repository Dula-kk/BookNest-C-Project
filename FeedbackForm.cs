using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BookNest
{
    public partial class FeedbackForm : Form
    {
        private List<FeedbackRecord> feedbacks;

        public FeedbackForm()
        {
            InitializeComponent();
            LoadFeedbacks();
        }

        private void LoadFeedbacks()
        {
            feedbacks = DatabaseHelper.GetAllFeedbacks();

            dgvFeedback.AutoGenerateColumns = false;
            dgvFeedback.Columns.Clear(); // Remove old columns
            dgvFeedback.DataSource = null;

            dgvFeedback.DataSource = feedbacks;

            dgvFeedback.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "FeedbackID", DataPropertyName = "FeedbackID" });
            dgvFeedback.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "UserID", DataPropertyName = "UserID" });
            dgvFeedback.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Username", DataPropertyName = "Username" });
            dgvFeedback.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Message", DataPropertyName = "Message" });
            dgvFeedback.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SubmittedAt", DataPropertyName = "SubmittedAt" });
        }


        private void btnSearch_Click(object sender, EventArgs e)
        { 
            string q = textBoxSearch.Text.Trim().ToLower();

            var filtered = feedbacks.Where(f =>
                f.Username?.ToLower().Contains(q) == true ||
                f.UserID.ToString().Contains(q)
            ).ToList();

            dgvFeedback.DataSource = filtered;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin(0, "admin");
            admin.LoadDashboard();
            this.Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
