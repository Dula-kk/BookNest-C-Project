using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookNest
{
    public partial class AllBooksForm : Form
    {
        private List<Book> allBooks;
        private int currentUserID;

        public AllBooksForm(int userId)
        {
            InitializeComponent();
            this.currentUserID = userId;
            LoadAllBooks();
        }

        private void LoadAllBooks()
        {
            allBooks = DatabaseHelper.GetAllBooks();
            flowLayoutPanel1.Controls.Clear();

            foreach (var book in allBooks)
            {
                Panel card = new Panel
                {
                    Size = new Size(180, 280),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(10)
                };

                PictureBox picCover = new PictureBox
                {
                    Size = new Size(160, 150),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Dock = DockStyle.Top
                };
                if (!string.IsNullOrEmpty(book.CoverImagePath) && File.Exists(book.CoverImagePath))
                    picCover.Image = Image.FromFile(book.CoverImagePath);

                Label lblTitle = new Label
                {
                    Text = book.Title,
                    Font = new Font("Arial", 9, FontStyle.Bold),
                    Height = 20,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top
                };

                Label lblAuthor = new Label
                {
                    Text = "by " + book.Author,
                    Height = 18,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top
                };

                Label lblGenre = new Label
                {
                    Text = "Genre: " + book.Genre,
                    Height = 18,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top
                };

                Button btnFav = new Button
                {
                    Text = "Add to Shelf",
                    Tag = book,
                    Dock = DockStyle.Bottom,
                    Height = 30
                };
                btnFav.Click += BtnFav_Click;

                Button btnRead = new Button
                {
                    Text = "Read",
                    Tag = book,
                    Dock = DockStyle.Bottom,
                    Height = 30
                };
                btnRead.Click += BtnRead_Click;

                card.Controls.Add(btnFav);
                card.Controls.Add(btnRead);
                card.Controls.Add(lblGenre);
                card.Controls.Add(lblAuthor);
                card.Controls.Add(lblTitle);
                card.Controls.Add(picCover);

                flowLayoutPanel1.Controls.Add(card);
            }
        }

        private void BtnFav_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Book book = btn.Tag as Book;

            bool success = DatabaseHelper.AddToFavorites(currentUserID, book.BookID);
            if (success)
                MessageBox.Show("Book added to My Shelf.");
            else
                MessageBox.Show("Book already in My Shelf or user not valid.");
        }

        private void BtnRead_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            Book book = btn.Tag as Book;

            BookPreviewForm preview = new BookPreviewForm(currentUserID, book);
            preview.Show();
            this.Hide();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            UserDashboard userDashboard = new UserDashboard(currentUserID);
            userDashboard.Show();
            this.Hide();
        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }
    }
}
