using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookNest
{
    public partial class SubscriptionForm : Form
    {
        private int currentUserID;
        private string selectedPlan = "";

        public SubscriptionForm(int userId)
        {
            InitializeComponent();
            this.currentUserID = userId;
            LoadCurrentPlan();
        }

        private void LoadCurrentPlan()
        {
            string plan = Subscription.GetPlan(currentUserID);

            if (plan == "Basic")
            {
                selectedPlan = "Basic";
                labelStatus.Text = "Current Plan: Basic ($10)";
                HighlightButton(basicBtn);
                DisablePlanSelection();
            }
            else if (plan == "Pro")
            {
                selectedPlan = "Pro";
                labelStatus.Text = "Current Plan: Pro ($20)";
                HighlightButton(btnPro);
                DisablePlanSelection();
            }
            else
            {
                labelStatus.Text = "No active subscription.";
            }
        }

        private void DisablePlanSelection()
        {
            basicBtn.Enabled = false;
            btnPro.Enabled = false;
            btnSave.Enabled = false;
        }

        private void HighlightButton(Button button)
        {
            basicBtn.BackColor = SystemColors.Control;
            btnPro.BackColor = SystemColors.Control;
            button.BackColor = Color.LightGreen;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedPlan))
            {
                MessageBox.Show("Please select a plan.", "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Confirm subscription to {selectedPlan}?", "Confirm", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                Subscription.Subscribe(currentUserID, selectedPlan);
                MessageBox.Show("Subscription successful!");
                LoadCurrentPlan(); // refresh status
            }
        }

        private void basicBtn_Click(object sender, EventArgs e)
        {
            selectedPlan = "Basic";
            labelStatus.Text = "Selected: Basic ($10)";
            
        }


        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            UserDashboard dashboard = new UserDashboard(currentUserID);
            dashboard.Show();
            this.Hide();
        }

        private void btnPro_Click_1(object sender, EventArgs e)
        {
            selectedPlan = "Pro";
            labelStatus.Text = "Selected: Pro ($20)";
           
        }
    }
}
