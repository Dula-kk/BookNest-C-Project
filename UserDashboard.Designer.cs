namespace BookNest
{
    partial class UserDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserDashboard));
            myShelfBtn = new Button();
            subsBtn = new Button();
            feedbackBtn = new Button();
            allBtn = new Button();
            labelCurrentUser = new Label();
            logoutBtn = new Button();
            btnProfile = new Button();
            SuspendLayout();
            // 
            // myShelfBtn
            // 
            myShelfBtn.BackColor = Color.Transparent;
            myShelfBtn.BackgroundImageLayout = ImageLayout.Stretch;
            myShelfBtn.FlatAppearance.BorderSize = 0;
            myShelfBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            myShelfBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            myShelfBtn.FlatStyle = FlatStyle.Flat;
            myShelfBtn.Location = new Point(261, 503);
            myShelfBtn.Name = "myShelfBtn";
            myShelfBtn.Size = new Size(117, 26);
            myShelfBtn.TabIndex = 0;
            myShelfBtn.UseVisualStyleBackColor = false;
            myShelfBtn.Click += myShelfBtn_Click;
            // 
            // subsBtn
            // 
            subsBtn.BackColor = Color.Transparent;
            subsBtn.BackgroundImageLayout = ImageLayout.Stretch;
            subsBtn.FlatAppearance.BorderSize = 0;
            subsBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            subsBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            subsBtn.FlatStyle = FlatStyle.Flat;
            subsBtn.Location = new Point(494, 500);
            subsBtn.Name = "subsBtn";
            subsBtn.Size = new Size(127, 23);
            subsBtn.TabIndex = 1;
            subsBtn.UseVisualStyleBackColor = false;
            subsBtn.Click += subsBtn_Click;
            // 
            // feedbackBtn
            // 
            feedbackBtn.BackColor = Color.Transparent;
            feedbackBtn.BackgroundImageLayout = ImageLayout.Stretch;
            feedbackBtn.FlatAppearance.BorderSize = 0;
            feedbackBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            feedbackBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            feedbackBtn.FlatStyle = FlatStyle.Flat;
            feedbackBtn.Location = new Point(731, 500);
            feedbackBtn.Name = "feedbackBtn";
            feedbackBtn.Size = new Size(120, 23);
            feedbackBtn.TabIndex = 2;
            feedbackBtn.UseVisualStyleBackColor = false;
            feedbackBtn.Click += feedbackBtn_Click;
            // 
            // allBtn
            // 
            allBtn.BackColor = Color.Transparent;
            allBtn.BackgroundImageLayout = ImageLayout.Stretch;
            allBtn.FlatAppearance.BorderSize = 0;
            allBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            allBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            allBtn.FlatStyle = FlatStyle.Flat;
            allBtn.Location = new Point(546, 222);
            allBtn.Name = "allBtn";
            allBtn.Size = new Size(127, 23);
            allBtn.TabIndex = 3;
            allBtn.UseVisualStyleBackColor = false;
            allBtn.Click += allBtn_Click;
            // 
            // labelCurrentUser
            // 
            labelCurrentUser.AutoSize = true;
            labelCurrentUser.BackColor = Color.Transparent;
            labelCurrentUser.FlatStyle = FlatStyle.Flat;
            labelCurrentUser.Font = new Font("Showcard Gothic", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelCurrentUser.ForeColor = SystemColors.ActiveCaptionText;
            labelCurrentUser.Location = new Point(543, 17);
            labelCurrentUser.Name = "labelCurrentUser";
            labelCurrentUser.Size = new Size(0, 33);
            labelCurrentUser.TabIndex = 4;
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
            logoutBtn.Location = new Point(12, 503);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(47, 46);
            logoutBtn.TabIndex = 5;
            logoutBtn.UseVisualStyleBackColor = false;
            logoutBtn.Click += logoutBtn_Click;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.Transparent;
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnProfile.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Location = new Point(68, 392);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(98, 41);
            btnProfile.TabIndex = 6;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            // 
            // UserDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(btnProfile);
            Controls.Add(logoutBtn);
            Controls.Add(labelCurrentUser);
            Controls.Add(allBtn);
            Controls.Add(feedbackBtn);
            Controls.Add(subsBtn);
            Controls.Add(myShelfBtn);
            Name = "UserDashboard";
            Text = "UserDashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button myShelfBtn;
        private Button subsBtn;
        private Button feedbackBtn;
        private Button allBtn;
        private Label labelCurrentUser;
        private Button logoutBtn;
        private Button btnProfile;
    }
}