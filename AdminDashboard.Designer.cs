namespace BookNest
{
    partial class AdminDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            lblTotalBooks = new Label();
            lblTotalUsers = new Label();
            btnBooks = new Button();
            btnUsers = new Button();
            btnReports = new Button();
            btnFeedback = new Button();
            chartGenres = new System.Windows.Forms.DataVisualization.Charting.Chart();
            searchBtn = new Button();
            textSearch = new TextBox();
            logoutBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)chartGenres).BeginInit();
            SuspendLayout();
            // 
            // lblTotalBooks
            // 
            lblTotalBooks.AutoSize = true;
            lblTotalBooks.BackColor = Color.Transparent;
            lblTotalBooks.FlatStyle = FlatStyle.Flat;
            lblTotalBooks.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalBooks.Location = new Point(376, 263);
            lblTotalBooks.Name = "lblTotalBooks";
            lblTotalBooks.Size = new Size(0, 27);
            lblTotalBooks.TabIndex = 0;
            // 
            // lblTotalUsers
            // 
            lblTotalUsers.AutoSize = true;
            lblTotalUsers.BackColor = Color.Transparent;
            lblTotalUsers.FlatStyle = FlatStyle.Flat;
            lblTotalUsers.Font = new Font("Showcard Gothic", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalUsers.Location = new Point(602, 264);
            lblTotalUsers.Name = "lblTotalUsers";
            lblTotalUsers.Size = new Size(0, 27);
            lblTotalUsers.TabIndex = 1;
            // 
            // btnBooks
            // 
            btnBooks.BackColor = Color.Transparent;
            btnBooks.BackgroundImageLayout = ImageLayout.Stretch;
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnBooks.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnBooks.FlatStyle = FlatStyle.Flat;
            btnBooks.Location = new Point(62, 233);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(156, 23);
            btnBooks.TabIndex = 2;
            btnBooks.UseVisualStyleBackColor = false;
            btnBooks.Click += btnBooks_Click;
            // 
            // btnUsers
            // 
            btnUsers.BackColor = Color.Transparent;
            btnUsers.BackgroundImageLayout = ImageLayout.Stretch;
            btnUsers.FlatAppearance.BorderSize = 0;
            btnUsers.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnUsers.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnUsers.FlatStyle = FlatStyle.Flat;
            btnUsers.Location = new Point(62, 302);
            btnUsers.Name = "btnUsers";
            btnUsers.Size = new Size(171, 23);
            btnUsers.TabIndex = 3;
            btnUsers.UseVisualStyleBackColor = false;
            btnUsers.Click += btnUsers_Click;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.Transparent;
            btnReports.BackgroundImageLayout = ImageLayout.Center;
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnReports.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Location = new Point(65, 372);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(162, 23);
            btnReports.TabIndex = 4;
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click_1;
            // 
            // btnFeedback
            // 
            btnFeedback.BackColor = Color.Transparent;
            btnFeedback.BackgroundImageLayout = ImageLayout.Center;
            btnFeedback.FlatAppearance.BorderSize = 0;
            btnFeedback.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnFeedback.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Location = new Point(65, 441);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(153, 23);
            btnFeedback.TabIndex = 5;
            btnFeedback.UseVisualStyleBackColor = false;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // chartGenres
            // 
            chartGenres.BackColor = Color.Transparent;
            chartGenres.BackgroundImageLayout = ImageLayout.Stretch;
            chartArea1.Name = "ChartArea1";
            chartGenres.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            chartGenres.Legends.Add(legend1);
            chartGenres.Location = new Point(717, 188);
            chartGenres.Name = "chartGenres";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            chartGenres.Series.Add(series1);
            chartGenres.Size = new Size(196, 121);
            chartGenres.TabIndex = 6;
            chartGenres.Text = "chart1";
            // 
            // searchBtn
            // 
            searchBtn.BackColor = Color.Transparent;
            searchBtn.BackgroundImageLayout = ImageLayout.Stretch;
            searchBtn.FlatAppearance.BorderSize = 0;
            searchBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            searchBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            searchBtn.FlatStyle = FlatStyle.Flat;
            searchBtn.Location = new Point(277, 45);
            searchBtn.Name = "searchBtn";
            searchBtn.Size = new Size(30, 23);
            searchBtn.TabIndex = 7;
            searchBtn.UseVisualStyleBackColor = false;
            searchBtn.Click += searchBtn_Click;
            // 
            // textSearch
            // 
            textSearch.BorderStyle = BorderStyle.None;
            textSearch.Location = new Point(312, 46);
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(145, 16);
            textSearch.TabIndex = 8;
            // 
            // logoutBtn
            // 
            logoutBtn.BackColor = Color.Transparent;
            logoutBtn.BackgroundImage = (Image)resources.GetObject("logoutBtn.BackgroundImage");
            logoutBtn.BackgroundImageLayout = ImageLayout.Stretch;
            logoutBtn.FlatAppearance.BorderSize = 0;
            logoutBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            logoutBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            logoutBtn.FlatStyle = FlatStyle.Flat;
            logoutBtn.Location = new Point(12, 515);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(38, 34);
            logoutBtn.TabIndex = 9;
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(logoutBtn);
            Controls.Add(textSearch);
            Controls.Add(searchBtn);
            Controls.Add(chartGenres);
            Controls.Add(btnFeedback);
            Controls.Add(btnReports);
            Controls.Add(btnUsers);
            Controls.Add(btnBooks);
            Controls.Add(lblTotalUsers);
            Controls.Add(lblTotalBooks);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            ((System.ComponentModel.ISupportInitialize)chartGenres).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTotalBooks;
        private Label lblTotalUsers;
        private Button btnBooks;
        private Button btnUsers;
        private Button btnReports;
        private Button btnFeedback;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGenres;
        private Button searchBtn;
        private TextBox textSearch;
        private Button logoutBtn;
    }
}