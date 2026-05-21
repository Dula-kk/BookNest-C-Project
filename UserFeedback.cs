using System;
using System.Windows.Forms;

namespace BookNest
{
    public partial class UserFeedback : Form
    {
        private int currentUserID;

        public UserFeedback(int userId)
        {
            InitializeComponent();
            this.currentUserID = userId;
        }

        private void submitBtn_Click(object sender, EventArgs e)
        {
            string msg = textBoxMessage.Text.Trim();

            if (msg.Length < 10)
            {
                MessageBox.Show("Feedback must be at least 10 characters.");
                return;
            }

            bool success = DatabaseHelper.SaveFeedback(currentUserID, msg);

            if (success)
            {
                MessageBox.Show("Feedback sent successfully!");
                textBoxMessage.Clear();
            }
            else
            {
                MessageBox.Show("Failed to send feedback. Please try again.");
            }
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            UserDashboard userDashboard = new UserDashboard(currentUserID);
            userDashboard.Show();
            this.Hide();
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
