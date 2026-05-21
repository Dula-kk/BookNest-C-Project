namespace BookNest
{
    partial class BookCrudForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookCrudForm));
            dgvBooks = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            pictureBoxCover = new PictureBox();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtGenre = new TextBox();
            txtPath = new TextBox();
            browseBtn1 = new Button();
            saveBtn = new Button();
            addBtn = new Button();
            updateBtn = new Button();
            deleteBtn = new Button();
            clearBtn = new Button();
            searchBtn = new Button();
            txtSearch = new TextBox();
            logoutBtn = new Button();
            backBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).BeginInit();
            SuspendLayout();
            // 
            // dgvBooks
            // 
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5 });
            dgvBooks.Location = new Point(357, 80);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.Size = new Size(544, 378);
            dgvBooks.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "Title";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "Author";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Genre";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "PDF Path";
            Column4.Name = "Column4";
            // 
            // Column5
            // 
            Column5.HeaderText = "Cover";
            Column5.Name = "Column5";
            // 
            // pictureBoxCover
            // 
            pictureBoxCover.BackColor = SystemColors.ActiveCaptionText;
            pictureBoxCover.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBoxCover.Location = new Point(163, 291);
            pictureBoxCover.Name = "pictureBoxCover";
            pictureBoxCover.Size = new Size(176, 143);
            pictureBoxCover.TabIndex = 1;
            pictureBoxCover.TabStop = false;
            // 
            // txtTitle
            // 
            txtTitle.BackColor = SystemColors.MenuText;
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.ForeColor = SystemColors.Window;
            txtTitle.Location = new Point(161, 90);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(156, 16);
            txtTitle.TabIndex = 2;
            // 
            // txtAuthor
            // 
            txtAuthor.BackColor = SystemColors.InactiveCaptionText;
            txtAuthor.BorderStyle = BorderStyle.None;
            txtAuthor.ForeColor = SystemColors.Window;
            txtAuthor.Location = new Point(164, 132);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(154, 16);
            txtAuthor.TabIndex = 3;
            // 
            // txtGenre
            // 
            txtGenre.BackColor = SystemColors.InactiveCaptionText;
            txtGenre.BorderStyle = BorderStyle.None;
            txtGenre.ForeColor = SystemColors.Window;
            txtGenre.Location = new Point(168, 176);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(156, 16);
            txtGenre.TabIndex = 4;
            // 
            // txtPath
            // 
            txtPath.BackColor = SystemColors.InactiveCaptionText;
            txtPath.BorderStyle = BorderStyle.None;
            txtPath.ForeColor = SystemColors.Window;
            txtPath.Location = new Point(166, 226);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(156, 16);
            txtPath.TabIndex = 5;
            // 
            // browseBtn1
            // 
            browseBtn1.BackColor = Color.Transparent;
            browseBtn1.BackgroundImageLayout = ImageLayout.Stretch;
            browseBtn1.FlatAppearance.BorderSize = 0;
            browseBtn1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            browseBtn1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            browseBtn1.FlatStyle = FlatStyle.Flat;
            browseBtn1.Location = new Point(195, 253);
            browseBtn1.Name = "browseBtn1";
            browseBtn1.Size = new Size(75, 23);
            browseBtn1.TabIndex = 6;
            browseBtn1.UseVisualStyleBackColor = false;
            browseBtn1.Click += browseBtn1_Click_1;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.Transparent;
            saveBtn.BackgroundImageLayout = ImageLayout.Stretch;
            saveBtn.FlatAppearance.BorderSize = 0;
            saveBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            saveBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            saveBtn.FlatStyle = FlatStyle.Flat;
            saveBtn.Location = new Point(195, 448);
            saveBtn.Name = "saveBtn";
            saveBtn.Size = new Size(75, 10);
            saveBtn.TabIndex = 7;
            saveBtn.UseVisualStyleBackColor = false;
            saveBtn.Click += saveBtn_Click_1;
            // 
            // addBtn
            // 
            addBtn.BackColor = Color.Transparent;
            addBtn.BackgroundImageLayout = ImageLayout.Stretch;
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            addBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            addBtn.FlatStyle = FlatStyle.Flat;
            addBtn.Location = new Point(560, 488);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(64, 21);
            addBtn.TabIndex = 9;
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click_1;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = Color.Transparent;
            updateBtn.BackgroundImageLayout = ImageLayout.Stretch;
            updateBtn.FlatAppearance.BorderSize = 0;
            updateBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            updateBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            updateBtn.FlatStyle = FlatStyle.Flat;
            updateBtn.Location = new Point(678, 485);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(75, 23);
            updateBtn.TabIndex = 10;
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click_1;
            // 
            // deleteBtn
            // 
            deleteBtn.BackColor = Color.Transparent;
            deleteBtn.BackgroundImageLayout = ImageLayout.Stretch;
            deleteBtn.FlatAppearance.BorderSize = 0;
            deleteBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            deleteBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Location = new Point(801, 488);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(75, 23);
            deleteBtn.TabIndex = 11;
            deleteBtn.UseVisualStyleBackColor = false;
            deleteBtn.Click += deleteBtn_Click_1;
            // 
            // clearBtn
            // 
            clearBtn.BackColor = Color.Transparent;
            clearBtn.BackgroundImageLayout = ImageLayout.Stretch;
            clearBtn.FlatAppearance.BorderSize = 0;
            clearBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            clearBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            clearBtn.FlatStyle = FlatStyle.Flat;
            clearBtn.Location = new Point(50, 494);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(75, 23);
            clearBtn.TabIndex = 12;
            clearBtn.UseVisualStyleBackColor = false;
            clearBtn.Click += clearBtn_Click_1;
            // 
            // searchBtn
            // 
            searchBtn.BackColor = Color.Transparent;
            searchBtn.BackgroundImageLayout = ImageLayout.Stretch;
            searchBtn.FlatAppearance.BorderSize = 0;
            searchBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            searchBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            searchBtn.FlatStyle = FlatStyle.Flat;
            searchBtn.Location = new Point(639, 35);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(30, 23);
            searchBtn.TabIndex = 13;
            searchBtn.UseVisualStyleBackColor = false;
            searchBtn.Click += searchBtn_Click;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = SystemColors.InactiveBorder;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(677, 39);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(124, 16);
            txtSearch.TabIndex = 14;
            // 
            // logoutBtn
            // 
            logoutBtn.BackColor = Color.Transparent;
            logoutBtn.BackgroundImage = (Image)resources.GetObject("logoutBtn.BackgroundImage");
            logoutBtn.BackgroundImageLayout = ImageLayout.Stretch;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Location = new Point(31, 518);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(44, 40);
            logoutBtn.TabIndex = 15;
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click_1;
            // 
            // backBtn
            // 
            backBtn.BackColor = Color.Transparent;
            backBtn.BackgroundImage = (Image)resources.GetObject("backBtn.BackgroundImage");
            backBtn.BackgroundImageLayout = ImageLayout.Stretch;
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            backBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            backBtn.FlatStyle = FlatStyle.Flat;
            backBtn.Location = new Point(879, 518);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(43, 28);
            backBtn.TabIndex = 16;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click_1;
            // 
            // BookCrudForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(txtSearch);
            Controls.Add(searchBtn);
            Controls.Add(clearBtn);
            Controls.Add(deleteBtn);
            Controls.Add(updateBtn);
            Controls.Add(addBtn);
            Controls.Add(saveBtn);
            Controls.Add(browseBtn1);
            Controls.Add(txtPath);
            Controls.Add(txtGenre);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(pictureBoxCover);
            Controls.Add(dgvBooks);
            Name = "BookCrudForm";
            Text = "BookCrudForm";
            Load += BookCrudForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCover).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvBooks;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private PictureBox pictureBoxCover;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtGenre;
        private TextBox txtPath;
        private Button browseBtn1;
        private Button saveBtn;
        private Button addBtn;
        private Button updateBtn;
        private Button deleteBtn;
        private Button clearBtn;
        private Button searchBtn;
        private TextBox txtSearch;
        private Button logoutBtn;
        private Button backBtn;
    }
}