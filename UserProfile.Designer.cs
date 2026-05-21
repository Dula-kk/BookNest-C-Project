namespace BookNest
{
    partial class UserProfile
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserProfile));
            btnSubmit = new Button();
            btnBack = new Button();
            btnLog = new Button();
            textUsername = new TextBox();
            textEmail = new TextBox();
            textPhone = new TextBox();
            textPassword = new TextBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // btnSubmit
            // 
            btnSubmit.BackColor = Color.Transparent;
            btnSubmit.BackgroundImageLayout = ImageLayout.Stretch;
            btnSubmit.FlatAppearance.BorderSize = 0;
            btnSubmit.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSubmit.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSubmit.FlatStyle = FlatStyle.Flat;
            btnSubmit.Location = new Point(601, 478);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(107, 32);
            btnSubmit.TabIndex = 0;
            btnSubmit.UseVisualStyleBackColor = false;
            btnSubmit.Click += btnSubmit_Click_1;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.Transparent;
            btnBack.BackgroundImage = (Image)resources.GetObject("btnBack.BackgroundImage");
            btnBack.BackgroundImageLayout = ImageLayout.Stretch;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnBack.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Location = new Point(891, 519);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(41, 30);
            btnBack.TabIndex = 1;
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // btnLog
            // 
            btnLog.BackColor = Color.Transparent;
            btnLog.BackgroundImage = (Image)resources.GetObject("btnLog.BackgroundImage");
            btnLog.BackgroundImageLayout = ImageLayout.Stretch;
            btnLog.FlatAppearance.BorderSize = 0;
            btnLog.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnLog.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnLog.FlatStyle = FlatStyle.Flat;
            btnLog.Location = new Point(9, 526);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(50, 26);
            btnLog.TabIndex = 2;
            btnLog.UseVisualStyleBackColor = false;
            btnLog.Click += btnLog_Click;
            // 
            // textUsername
            // 
            textUsername.BackColor = SystemColors.GradientInactiveCaption;
            textUsername.BorderStyle = BorderStyle.None;
            textUsername.Location = new Point(465, 127);
            textUsername.Name = "textUsername";
            textUsername.Size = new Size(405, 16);
            textUsername.TabIndex = 3;
            // 
            // textEmail
            // 
            textEmail.BackColor = SystemColors.GradientInactiveCaption;
            textEmail.BorderStyle = BorderStyle.None;
            textEmail.Location = new Point(465, 209);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(405, 16);
            textEmail.TabIndex = 4;
            // 
            // textPhone
            // 
            textPhone.BackColor = SystemColors.GradientInactiveCaption;
            textPhone.BorderStyle = BorderStyle.None;
            textPhone.Location = new Point(465, 286);
            textPhone.Name = "textPhone";
            textPhone.Size = new Size(405, 16);
            textPhone.TabIndex = 5;
            // 
            // textPassword
            // 
            textPassword.BackColor = SystemColors.GradientInactiveCaption;
            textPassword.BorderStyle = BorderStyle.None;
            textPassword.Location = new Point(466, 379);
            textPassword.Name = "textPassword";
            textPassword.Size = new Size(402, 16);
            textPassword.TabIndex = 6;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = SystemColors.HighlightText;
            checkBox1.FlatStyle = FlatStyle.Flat;
            checkBox1.Location = new Point(467, 421);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(105, 19);
            checkBox1.TabIndex = 7;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // UserProfile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(checkBox1);
            Controls.Add(textPassword);
            Controls.Add(textPhone);
            Controls.Add(textEmail);
            Controls.Add(textUsername);
            Controls.Add(btnLog);
            Controls.Add(btnBack);
            Controls.Add(btnSubmit);
            Name = "UserProfile";
            Text = "UserProfile";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSubmit;
        private Button btnBack;
        private Button btnLog;
        private TextBox textUsername;
        private TextBox textEmail;
        private TextBox textPhone;
        private TextBox textPassword;
        private CheckBox checkBox1;
    }
}