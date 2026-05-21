namespace BookNest
{
    partial class BookPreviewForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BookPreviewForm));
            btnReadPreview = new Button();
            btnReadFull = new Button();
            labelStatus = new Label();
            lblTitle = new Label();
            lblAuthor = new Label();
            lblStatus = new Label();
            logoutBtn = new Button();
            backBtn = new Button();
            btnDownload = new Button();
            SuspendLayout();
            // 
            // btnReadPreview
            // 
            btnReadPreview.BackColor = Color.Transparent;
            btnReadPreview.BackgroundImageLayout = ImageLayout.Stretch;
            btnReadPreview.FlatAppearance.BorderSize = 0;
            btnReadPreview.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnReadPreview.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnReadPreview.FlatStyle = FlatStyle.Flat;
            btnReadPreview.Location = new Point(48, 254);
            btnReadPreview.Name = "btnReadPreview";
            btnReadPreview.Size = new Size(229, 28);
            btnReadPreview.TabIndex = 0;
            btnReadPreview.UseVisualStyleBackColor = false;
            btnReadPreview.Click += btnReadPreview_Click;
            // 
            // btnReadFull
            // 
            btnReadFull.BackColor = Color.Transparent;
            btnReadFull.BackgroundImageLayout = ImageLayout.Stretch;
            btnReadFull.FlatAppearance.BorderSize = 0;
            btnReadFull.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnReadFull.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnReadFull.FlatStyle = FlatStyle.Flat;
            btnReadFull.Location = new Point(360, 254);
            btnReadFull.Name = "btnReadFull";
            btnReadFull.Size = new Size(220, 34);
            btnReadFull.TabIndex = 1;
            btnReadFull.UseVisualStyleBackColor = false;
            btnReadFull.Click += btnReadFull_Click_1;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.BackColor = Color.Transparent;
            labelStatus.FlatStyle = FlatStyle.Flat;
            labelStatus.Location = new Point(443, 201);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 15);
            labelStatus.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.FlatStyle = FlatStyle.Flat;
            lblTitle.Location = new Point(102, 167);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(0, 15);
            lblTitle.TabIndex = 4;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.FlatStyle = FlatStyle.Flat;
            lblAuthor.Location = new Point(369, 167);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(0, 15);
            lblAuthor.TabIndex = 5;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.FlatStyle = FlatStyle.Flat;
            lblStatus.Location = new Point(603, 167);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 15);
            lblStatus.TabIndex = 6;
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
            logoutBtn.Location = new Point(14, 518);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(40, 32);
            logoutBtn.TabIndex = 7;
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click;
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
            backBtn.Location = new Point(904, 520);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(36, 36);
            backBtn.TabIndex = 8;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // btnDownload
            // 
            btnDownload.BackColor = Color.Transparent;
            btnDownload.BackgroundImageLayout = ImageLayout.Stretch;
            btnDownload.FlatAppearance.BorderSize = 0;
            btnDownload.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnDownload.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnDownload.FlatStyle = FlatStyle.Flat;
            btnDownload.Location = new Point(652, 249);
            btnDownload.Name = "btnDownload";
            btnDownload.Size = new Size(206, 39);
            btnDownload.TabIndex = 9;
            btnDownload.UseVisualStyleBackColor = false;
            btnDownload.Click += btnDownload_Click_1;
            // 
            // BookPreviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(btnDownload);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(lblStatus);
            Controls.Add(lblAuthor);
            Controls.Add(lblTitle);
            Controls.Add(labelStatus);
            Controls.Add(btnReadFull);
            Controls.Add(btnReadPreview);
            Name = "BookPreviewForm";
            Text = "BookPreviewForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnReadPreview;
        private Button btnReadFull;
        private Label labelStatus;
        private Label lblTitle;
        private Label lblAuthor;
        private Label lblStatus;
        private Button logoutBtn;
        private Button backBtn;
        private Button btnDownload;
    }
}