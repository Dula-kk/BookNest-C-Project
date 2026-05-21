using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BookNest
{
    public partial class BookCrudForm : Form
    {
        private List<Book> books;
        private string pickedPdfPath = "";
        private string pickedCoverPath = "";

        public BookCrudForm()
        {
            InitializeComponent();
            SetupGrid();
            LoadBooks();

            // Hook events (if not already wired in Designer)
            dgvBooks.CellFormatting += dgvBooks_CellFormatting;
            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
        }

        #region Helpers: file copy and sanitizing

        private string SavePdfToLibrary(string selectedPdfPath, string title)
        {
            if (string.IsNullOrWhiteSpace(selectedPdfPath) || !File.Exists(selectedPdfPath))
                return "";

            if (!selectedPdfPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only PDF files are allowed.");
                return "";
            }

            var lib = DatabaseHelper.GetBooksLibraryPath();
            var fileName = $"{Sanitize(title)}_{Guid.NewGuid():N}.pdf";
            var dest = Path.Combine(lib, fileName);
            File.Copy(selectedPdfPath, dest, true);
            return dest;
        }

        private string SaveCoverToLibrary(string selectedImagePath, string title)
        {
            if (string.IsNullOrWhiteSpace(selectedImagePath) || !File.Exists(selectedImagePath))
                return "";

            var ext = Path.GetExtension(selectedImagePath);
            if (string.IsNullOrEmpty(ext)) ext = ".jpg";

            var lib = DatabaseHelper.GetCoversLibraryPath();
            var fileName = $"{Sanitize(title)}_{Guid.NewGuid():N}{ext}";
            var dest = Path.Combine(lib, fileName);
            File.Copy(selectedImagePath, dest, true);
            return dest;
        }

        private string Sanitize(string s)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                s = s.Replace(c, '_');
            return string.IsNullOrWhiteSpace(s) ? "Book" : s.Trim();
        }

        #endregion

        #region Grid wiring

        private void SetupGrid()
        {
            dgvBooks.Columns.Clear();
            dgvBooks.AutoGenerateColumns = false;

            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.ReadOnly = true;
            dgvBooks.MultiSelect = false;
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


            dgvBooks.RowHeadersVisible = false;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvBooks.RowTemplate.Height = 54;
            dgvBooks.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvBooks.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvBooks.ColumnHeadersHeight = 34;


            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Title",
                HeaderText = "Title",
                DataPropertyName = "Title",
                FillWeight = 45,
                SortMode = DataGridViewColumnSortMode.Automatic
            });


            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Author",
                HeaderText = "Author",
                DataPropertyName = "Author",
                FillWeight = 22,
                SortMode = DataGridViewColumnSortMode.Automatic
            });

            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Genre",
                HeaderText = "Genre",
                DataPropertyName = "Genre",
                FillWeight = 15,
                SortMode = DataGridViewColumnSortMode.Automatic
            });


            dgvBooks.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PDFPath",
                HeaderText = "PDF",
                DataPropertyName = "PDFPath",
                FillWeight = 10
            });


            var imgCol = new DataGridViewImageColumn
            {
                Name = "Cover",
                HeaderText = "Cover",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 70,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            };
            dgvBooks.Columns.Add(imgCol);


            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
        }

        private void LoadBooks()
        {
            books = DatabaseHelper.GetAllBooks();
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = books;
        }

        private void dgvBooks_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBooks.Columns[e.ColumnIndex].Name != "Cover") return;

            var book = dgvBooks.Rows[e.RowIndex].DataBoundItem as Book;
            if (book == null || string.IsNullOrEmpty(book.CoverImagePath) || !File.Exists(book.CoverImagePath))
            { e.Value = null; return; }

            try
            {
                using var fs = new FileStream(book.CoverImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var img = Image.FromStream(fs);
                e.Value = new Bitmap(img);
            }
            catch { e.Value = null; }
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            var selected = dgvBooks.CurrentRow.DataBoundItem as Book;
            if (selected == null) return;

            txtTitle.Text = selected.Title;
            txtAuthor.Text = selected.Author;
            txtGenre.Text = selected.Genre;
            txtPath.Text = selected.PDFPath;

            try
            {
                pictureBoxCover.Image = (!string.IsNullOrEmpty(selected.CoverImagePath) && File.Exists(selected.CoverImagePath))
                    ? Image.FromFile(selected.CoverImagePath)
                    : null;
            }
            catch
            {
                pictureBoxCover.Image = null;
            }


            pickedPdfPath = "";
            pickedCoverPath = "";
        }

        #endregion

        #region Form actions (Add/Update/Delete/Browse)

        private void ClearInputs()
        {
            txtTitle.Clear();
            txtAuthor.Clear();
            txtGenre.Clear();
            txtPath.Clear();
            pictureBoxCover.Image = null;
            pickedPdfPath = "";
            pickedCoverPath = "";
        }

        #endregion

        private void searchBtn_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

            var books = DatabaseHelper.GetAllBooks();
            var filteredBooks = books
                .Where(b => b.Title.ToLower().Contains(keyword) ||
                            b.Author.ToLower().Contains(keyword) ||
                            b.Genre.ToLower().Contains(keyword))
                .ToList();

            dgvBooks.DataSource = null;
            dgvBooks.DataSource = filteredBooks;

            if (filteredBooks.Count == 0)
            {
                MessageBox.Show("No matching books found.");
            }

            return;
        }

        private void saveBtn_Click_1(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Image Files|*.jpg;*.jpeg;*.png" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pickedCoverPath = ofd.FileName;
                    pictureBoxCover.ImageLocation = pickedCoverPath;
                    MessageBox.Show("Cover image selected.");
                }
            }
        }

        private void addBtn_Click_1(object sender, EventArgs e)
        {
            var title = txtTitle.Text.Trim();
            var author = txtAuthor.Text.Trim();
            var genre = txtGenre.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Title and Author are required.");
                return;
            }

            var pdfPathFinal = SavePdfToLibrary(pickedPdfPath, title);
            var coverPathFinal = SaveCoverToLibrary(pickedCoverPath, title);

            var book = new Book(0, title, author, genre, pdfPathFinal, coverPathFinal);
            DatabaseHelper.AddBook(book);

            MessageBox.Show("Book added successfully.");
            ClearInputs();
            LoadBooks();
        }

        private void BookCrudForm_Load(object sender, EventArgs e)
        {

        }

        private void updateBtn_Click_1(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null)
            {
                MessageBox.Show("Select a book first.");
                return;
            }

            var selected = dgvBooks.CurrentRow.DataBoundItem as Book;
            if (selected == null) return;

            var newTitle = txtTitle.Text.Trim();
            var newAuthor = txtAuthor.Text.Trim();
            var newGenre = txtGenre.Text.Trim();

            var newPdfPath = selected.PDFPath;
            if (!string.IsNullOrEmpty(pickedPdfPath))
                newPdfPath = SavePdfToLibrary(pickedPdfPath, newTitle);

            var newCoverPath = selected.CoverImagePath;
            if (!string.IsNullOrEmpty(pickedCoverPath))
                newCoverPath = SaveCoverToLibrary(pickedCoverPath, newTitle);

            if (MessageBox.Show("Update this book?", "Confirm Update",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            selected.Title = newTitle;
            selected.Author = newAuthor;
            selected.Genre = newGenre;
            selected.PDFPath = newPdfPath;
            selected.CoverImagePath = newCoverPath;

            DatabaseHelper.UpdateBook(selected);
            MessageBox.Show("Book updated successfully.");
            ClearInputs();
            LoadBooks();
        }

        private void deleteBtn_Click_1(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) return;

            var selected = dgvBooks.CurrentRow.DataBoundItem as Book;
            if (selected == null) return;

            if (MessageBox.Show($"Delete '{selected.Title}'?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            DatabaseHelper.DeleteBook(selected.BookID);
            MessageBox.Show("Book deleted.");
            ClearInputs();
            LoadBooks();
        }

        private void browseBtn1_Click_1(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "PDF Files|*.pdf" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pickedPdfPath = ofd.FileName;
                    txtPath.Text = pickedPdfPath;
                    MessageBox.Show("PDF selected.");
                }
            }
        }

        private void logoutBtn_Click_1(object sender, EventArgs e)
        {
            new LoginForm().Show();
            Hide();
        }

        private void backBtn_Click_1(object sender, EventArgs e)
        {
            new Admin(0, "admin").LoadDashboard();
            Hide();
        }

        private void clearBtn_Click_1(object sender, EventArgs e)
        {
            ClearInputs();
        }
    }
}

