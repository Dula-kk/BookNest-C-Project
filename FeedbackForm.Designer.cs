namespace BookNest
{
    partial class FeedbackForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeedbackForm));
            dgvFeedback = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            btnSearch = new Button();
            textBoxSearch = new TextBox();
            logoutBtn = new Button();
            backBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).BeginInit();
            SuspendLayout();
            // 
            // dgvFeedback
            // 
            dgvFeedback.BackgroundColor = SystemColors.ButtonHighlight;
            dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFeedback.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4 });
            dgvFeedback.Location = new Point(273, 187);
            dgvFeedback.Name = "dgvFeedback";
            dgvFeedback.Size = new Size(443, 150);
            dgvFeedback.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "FeedbackID";
            Column1.Name = "Column1";
            // 
            // Column2
            // 
            Column2.HeaderText = "UserID";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Message";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = " SubmittedAt";
            Column4.Name = "Column4";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Transparent;
            btnSearch.BackgroundImageLayout = ImageLayout.Stretch;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(862, 115);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(52, 23);
            btnSearch.TabIndex = 1;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.BackColor = Color.WhiteSmoke;
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Location = new Point(699, 120);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(157, 16);
            textBoxSearch.TabIndex = 2;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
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
            logoutBtn.Location = new Point(7, 518);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(47, 31);
            logoutBtn.TabIndex = 3;
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += button1_Click;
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
            backBtn.Location = new Point(897, 518);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(41, 31);
            backBtn.TabIndex = 4;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // FeedbackForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(textBoxSearch);
            Controls.Add(btnSearch);
            Controls.Add(dgvFeedback);
            DoubleBuffered = true;
            Name = "FeedbackForm";
            Text = "FeedbackForm";
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFeedback;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button btnSearch;
        private TextBox textBoxSearch;
        private Button logoutBtn;
        private Button backBtn;
    }
}