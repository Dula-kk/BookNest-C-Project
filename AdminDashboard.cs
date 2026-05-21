using System;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace BookNest
{
    public partial class AdminDashboard : Form
    {
        private Admin adminUser;

        public AdminDashboard(Admin admin)
        {
            InitializeComponent();
            this.adminUser = admin;

            LoadDashboardStats();
            LoadGenreChart();
        }

        private void LoadDashboardStats()
        {
            int totalBooks = DatabaseHelper.GetBookCount();
            int totalUsers = DatabaseHelper.GetUserCount();

            lblTotalBooks.Text = totalBooks.ToString();
            lblTotalUsers.Text = totalUsers.ToString();
        }

        private void LoadGenreChart()
        {
            chartGenres.Series.Clear();
            chartGenres.Titles.Clear();

            if (chartGenres.ChartAreas.Count == 0)
                chartGenres.ChartAreas.Add(new ChartArea());

            Series series = new Series("Genres")
            {
                ChartType = SeriesChartType.Pie
            };
            chartGenres.Series.Add(series);

            var books = DatabaseHelper.GetAllBooks();
            var genreGroups = books.GroupBy(b => b.Genre)
                                   .Select(g => new { Genre = g.Key, Count = g.Count() });

            foreach (var item in genreGroups)
            {
                series.Points.AddXY(item.Genre, item.Count);
            }

            series.Label = "#PERCENT{P0}";
            series.LegendText = "#VALX";
            chartGenres.Legends[0].Enabled = true;
        }

        private void btnBooks_Click(object sender, EventArgs e)
        {
            BookCrudForm form = new BookCrudForm();
            form.Show();
            this.Hide();
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UserCrudForm form = new UserCrudForm();
            form.Show();
            this.Hide();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            string keyword = textSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a keyword to search.");
                return;
             
            }

            var books = DatabaseHelper.GetAllBooks();
            var found = books.Where(b => b.Title.ToLower().Contains(keyword) || b.Author.ToLower().Contains(keyword)).ToList();

            if (found.Any())
            {
                string result = string.Join("\n", found.Select(b => $"{b.Title} by {b.Author}"));
                MessageBox.Show($"{found.Count} result(s):\n{result}");
            }
            else
            {
                MessageBox.Show("No books found.");
            }
        }

        private void btnReports_Click_1(object sender, EventArgs e)
        {

            ReportForm form = new ReportForm();
            form.Show();
            this.Hide();
        }

       
        private void btnFeedback_Click(object sender, EventArgs e)
        {
            FeedbackForm form = new FeedbackForm();
            form.Show();
            this.Hide();
        }
    }
}
