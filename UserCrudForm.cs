using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BookNest
{
    public partial class UserCrudForm : Form
    {
        private List<UserRecord> users;

        public UserCrudForm()
        {
            InitializeComponent();
            LoadUsers();
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.MultiSelect = false;
            dgvUsers.CellClick += dgvUsers_CellClick;
        }

        private void LoadUsers()
        {
            users = DatabaseHelper.GetAllUsers();

            dgvUsers.DataSource = null;
            dgvUsers.Columns.Clear(); // Prevent duplicates

            dgvUsers.AutoGenerateColumns = true;
            dgvUsers.DataSource = users;

            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.ReadOnly = true;


        }
        private void ClearInputs()
        {
            textUsername.Clear();
            textEmail.Clear();
            textContact.Clear();
            textPassword.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string username = textUsername.Text.Trim();
            string email = textEmail.Text.Trim();
            string contact = textContact.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Username and Password are required.");
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                MessageBox.Show("Enter a valid email.");
                return;
            }

            if (contact.Length < 5)
            {
                MessageBox.Show("Contact number too short.");
                return;
            }

            if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Username already exists.");
                return;
            }

            string hash = BCrypt.Net.BCrypt.HashPassword(password);
            string role = "EndUser";

            bool success = DatabaseHelper.AddUser(username, email, contact, hash, role);

            if (success)
            {
                MessageBox.Show("User added.");
                LoadUsers();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Failed to add user.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dgvUsers.CurrentRow != null)
            {
                UserRecord selected = (UserRecord)dgvUsers.CurrentRow.DataBoundItem;

                // Read updated values from text boxes
                string newEmail = textEmail.Text.Trim();
                string newContact = textContact.Text.Trim();
                string newPassword = textPassword.Text; 

                // Basic validations
                if (!newEmail.Contains("@") || !newEmail.Contains("."))
                {
                    MessageBox.Show("Enter a valid email.");
                    return;
                }

                if (newContact.Length < 5)
                {
                    MessageBox.Show("Contact number too short.");
                    return;
                }

                // Confirm update
                DialogResult confirm = MessageBox.Show("Update this user?", "Confirm", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    // Update fields
                    selected.Email = newEmail;
                    selected.ContactNo = newContact;

                    // Update email/contact
                    DatabaseHelper.UpdateUser(selected);

                    // If password changed, update separately
                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        string hash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                        DatabaseHelper.UpdateUserPassword(selected.UserID, hash);
                    }

                    LoadUsers();
                    ClearInputs();
                    MessageBox.Show("User updated successfully.");
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                UserRecord selected = (UserRecord)dgvUsers.CurrentRow.DataBoundItem;
                DialogResult confirm = MessageBox.Show($"Delete user {selected.Username}?", "Confirm", MessageBoxButtons.YesNo);
                if (confirm == DialogResult.Yes)
                {
                    DatabaseHelper.DeleteUser(selected.UserID);
                    LoadUsers();
                    ClearInputs();
                    MessageBox.Show("User deleted.");
                }
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

                // Read values directly from cells
                textUsername.Text = row.Cells["Username"].Value?.ToString();
                textEmail.Text = row.Cells["Email"].Value?.ToString();
                textContact.Text = row.Cells["ContactNo"].Value?.ToString();

               
                textPassword.Clear();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = textSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                LoadUsers();
                return;
            }

            var filtered = users.Where(u =>
                u.Username.ToLower().Contains(keyword) ||
                u.Email.ToLower().Contains(keyword)).ToList();

            dgvUsers.DataSource = null;
            dgvUsers.DataSource = filtered;
            textSearch.Clear();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            Admin admin = new Admin(0, "admin");
            admin.LoadDashboard();
            this.Hide();
        }
    }
}
