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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnRegi_Click(object sender, EventArgs e)
        {

            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string contactNo = txtContactNo.Text.Trim();
            string password = txtPassword.Text;


            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) ||
                string.IsNullOrEmpty(contactNo) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            string message;
            bool success = AuthManager.RegisterUser(username, email, contactNo, password, out message);
            MessageBox.Show(message);
            if (success)
            {
                LoginForm loginfm = new LoginForm();
                loginfm.Show();
                this.Hide();
            }
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            LoginForm loginfm = new LoginForm();
            loginfm.Show();
            this.Hide();

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

