using System;
using System.Windows.Forms;

namespace BookNest
{
    public partial class UserDashboard : Form
    {
        private readonly int currentUserID;
        private readonly string currentUsername;

        public UserDashboard(int userId, string username)
        {
            InitializeComponent();

            currentUserID = userId;
            currentUsername = username ?? "User";

            labelCurrentUser.Text = $"{currentUsername}";
        }
        public UserDashboard(int userId)

    :   this(userId, DatabaseHelper.GetUsernameByID(userId))
        {
           
        }


        private void subsBtn_Click(object sender, EventArgs e)
        {
            var subscriptionForm = new SubscriptionForm(currentUserID);
            subscriptionForm.Show();
            this.Hide();
        }

        private void allBtn_Click(object sender, EventArgs e)
        {
            var allBooks = new AllBooksForm(currentUserID);
            allBooks.Show();
            this.Hide();
        }

        private void feedbackBtn_Click(object sender, EventArgs e)
        {
            var userFeedback = new UserFeedback(currentUserID);
            userFeedback.Show();
            this.Hide();
        }

        private void myShelfBtn_Click(object sender, EventArgs e)
        {
            var myShelfForm = new MyShelfForm(currentUserID);
            myShelfForm.Show();
            this.Hide();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            var profile = new UserProfile(currentUserID,currentUsername);
            profile.Show();
            this.Hide();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            var login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
