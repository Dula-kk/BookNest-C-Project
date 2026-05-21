using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookNest
{
    public partial class MyShelfForm : Form
    {
        private int currentUserID;
        private List<Book> favoriteBooks;

        public MyShelfForm(int userId)
        {
            InitializeComponent();
            this.currentUserID = userId;
            LoadShelf();
        }

        private void LoadShelf()
        {
            favoriteBooks = DatabaseHelper.GetFavorites(currentUserID);
            flowLayoutPanel1.Controls.Clear();

            foreach (var book in favoriteBooks)
            {
                Panel card = new Panel
                {
                    Size = new Size(200, 280),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(10)
                };

                PictureBox coverPic = new PictureBox
                {
                    Size = new Size(180, 120),
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = File.Exists(book.CoverImagePath) ? Image.FromFile(book.CoverImagePath) : null,
                    Dock = DockStyle.Top
                };

                Label lblTitle = new Label
                {
                    Text = book.Title,
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 30
                };

                Label lblAuthor = new Label
                {
                    Text = "by " + book.Author,
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Height = 20
                };

                Label lblGenre = new Label
                {
                    Text = "Genre: " + book.Genre,
                    Dock = DockStyle.Top,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Height = 20
                };

                Button btnRead = new Button
                {
                    Text = "Read",
                    Dock = DockStyle.Bottom,
                    Tag = book,
                    Height = 30
                };
                btnRead.Click += BtnRead_Click;

                Button btnRemove = new Button
                {
                    Text = "Remove",
                    Dock = DockStyle.Bottom,
                    Tag = book,
                    Height = 30
                };
                btnRemove.Click += BtnRemove_Click;

                card.Controls.Add(btnRemove);
                card.Controls.Add(btnRead);
                card.Controls.Add(lblGenre);
                card.Controls.Add(lblAuthor);
                card.Controls.Add(lblTitle);
                card.Controls.Add(coverPic);

                flowLayoutPanel1.Controls.Add(card);
            }
            this.Hide();
        }

        private void BtnRead_Click(object sender, EventArgs e)
        {
            Book book = (sender as Button).Tag as Book;
            if (File.Exists(book.PDFPath))
            {
                BookPreviewForm preview = new BookPreviewForm(currentUserID, book);
                preview.Show();
            }
            else
            {
                MessageBox.Show("PDF file not found.");
            }
            this.Hide();
        }

        private void BtnRemove_Click(object sender, EventArgs e)
        {
            Book book = (sender as Button).Tag as Book;

            DialogResult result = MessageBox.Show($"Remove '{book.Title}' from shelf?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                DatabaseHelper.RemoveFavorite(currentUserID, book.BookID);
                LoadShelf();
                MessageBox.Show("Removed from My Shelf.");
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
    }
}
