using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookNest
{
    public partial class UserProfile : Form

    {
        private readonly int currentUserId;
        private readonly string currentUserName;
        public UserProfile(int userId, string username)
        {
            InitializeComponent();
            currentUserId = userId;
            currentUserName = currentUserName;


            textPassword.UseSystemPasswordChar = true;

            LoadUserInfo();
            this.currentUserName = username;
        }
        private void LoadUserInfo()
        {
            var user = DatabaseHelper.GetUserByID(currentUserId);
            if (user == null)
            {
                MessageBox.Show("User not found.");
                Close();
                return;
            }

            textUsername.Text = user.Username;
            textEmail.Text = user.Email;
            textPhone.Text = user.ContactNo ?? string.Empty;
            textPassword.Text = string.Empty;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new UserDashboard(currentUserId,currentUserName).Show();
            Close();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {

            string username = textUsername.Text.Trim();
            string email = textEmail.Text.Trim();
            string phone = textPhone.Text.Trim();
            string newPassword = textPassword.Text; 

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Username and Email are required.");
                return;
            }

            bool ok = DatabaseHelper.UpdateUserInfo(currentUserId, username, email, phone, newPassword);
            if (ok)
            {
                MessageBox.Show("Profile updated successfully.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                new UserDashboard(currentUserId,currentUserName).Show();
                this.Close();
                
            }
            else
            {
                MessageBox.Show("No changes were saved.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
