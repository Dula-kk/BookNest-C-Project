namespace BookNest
{
    partial class ReportForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReportForm));
            bookRepBtn = new Button();
            userRepBtn = new Button();
            feedbackBtn = new Button();
            logoutBtn = new Button();
            backBtn = new Button();
            SuspendLayout();
            // 
            // bookRepBtn
            // 
            bookRepBtn.BackColor = Color.Transparent;
            bookRepBtn.BackgroundImageLayout = ImageLayout.Stretch;
            bookRepBtn.FlatAppearance.BorderSize = 0;
            bookRepBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            bookRepBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            bookRepBtn.FlatStyle = FlatStyle.Flat;
            bookRepBtn.Location = new Point(394, 374);
            bookRepBtn.Name = "bookRepBtn";
            bookRepBtn.Size = new Size(137, 23);
            bookRepBtn.TabIndex = 0;
            bookRepBtn.UseVisualStyleBackColor = false;
            bookRepBtn.Click += bookRepBtn_Click;
            // 
            // userRepBtn
            // 
            userRepBtn.BackColor = Color.Transparent;
            userRepBtn.BackgroundImageLayout = ImageLayout.Stretch;
            userRepBtn.FlatAppearance.BorderSize = 0;
            userRepBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            userRepBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            userRepBtn.FlatStyle = FlatStyle.Flat;
            userRepBtn.Location = new Point(682, 374);
            userRepBtn.Name = "userRepBtn";
            userRepBtn.Size = new Size(134, 23);
            userRepBtn.TabIndex = 1;
            userRepBtn.UseVisualStyleBackColor = false;
            userRepBtn.Click += userRepBtn_Click;
            // 
            // feedbackBtn
            // 
            feedbackBtn.BackColor = Color.Transparent;
            feedbackBtn.BackgroundImageLayout = ImageLayout.Stretch;
            feedbackBtn.FlatAppearance.BorderSize = 0;
            feedbackBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            feedbackBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            feedbackBtn.FlatStyle = FlatStyle.Flat;
            feedbackBtn.Location = new Point(543, 453);
            feedbackBtn.Name = "feedbackBtn";
            feedbackBtn.Size = new Size(155, 23);
            feedbackBtn.TabIndex = 2;
            feedbackBtn.UseVisualStyleBackColor = false;
            feedbackBtn.Click += feedbackBtn_Click;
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
            logoutBtn.Location = new Point(10, 531);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(48, 23);
            logoutBtn.TabIndex = 3;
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
            backBtn.Location = new Point(897, 523);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(45, 31);
            backBtn.TabIndex = 4;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += button2_Click;
            // 
            // ReportForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(feedbackBtn);
            Controls.Add(userRepBtn);
            Controls.Add(bookRepBtn);
            Name = "ReportForm";
            Text = "ReportForm";
            Load += ReportForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button bookRepBtn;
        private Button userRepBtn;
        private Button feedbackBtn;
        private Button logoutBtn;
        private Button backBtn;
    }
}