using System;
using System.Windows.Forms;

namespace BookNest
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            txtPasswordLogin.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string username = txtUsernameLogin.Text.Trim();
            string password = txtPasswordLogin.Text;

            if (username == "admin" && password == "admin123")
            {
                MessageBox.Show("Admin login successful.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Admin admin = new Admin(0, "admin");
                admin.LoadDashboard();
                this.Hide();
                return;
            }

            User user;
            bool valid = DatabaseHelper.ValidateUser(username, password, out user);
            if (valid && user != null)
            {
                MessageBox.Show("Login successful. Welcome!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                var dashboard = new UserDashboard(user.UserID, user.Username);
                dashboard.Show();
                this.Hide();
            }
        }

        private void btnRegi_Click(object sender, EventArgs e)
        {
            RegisterForm regForm = new RegisterForm();
            regForm.Show();
            this.Hide();
        }

        private void txtPasswordLogin_TextChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPasswordLogin.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}
