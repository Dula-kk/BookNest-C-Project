namespace BookNest
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            btnRegi = new Button();
            btnLog = new Button();
            txtUsername = new TextBox();
            txtEmail = new TextBox();
            txtContactNo = new TextBox();
            txtPassword = new TextBox();
            SuspendLayout();
            // 
            // btnRegi
            // 
            btnRegi.BackColor = Color.Transparent;
            btnRegi.BackgroundImageLayout = ImageLayout.Stretch;
            btnRegi.FlatAppearance.BorderSize = 0;
            btnRegi.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnRegi.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnRegi.FlatStyle = FlatStyle.Flat;
            btnRegi.Location = new Point(567, 367);
            btnRegi.Name = "btnRegi";
            btnRegi.Size = new Size(118, 23);
            btnRegi.TabIndex = 0;
            btnRegi.UseVisualStyleBackColor = false;
            btnRegi.Click += btnRegi_Click;
            // 
            // btnLog
            // 
            btnLog.BackColor = Color.Transparent;
            btnLog.BackgroundImageLayout = ImageLayout.Stretch;
            btnLog.FlatAppearance.BorderSize = 0;
            btnLog.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnLog.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnLog.FlatStyle = FlatStyle.Flat;
            btnLog.Location = new Point(720, 431);
            btnLog.Name = "btnLog";
            btnLog.Size = new Size(93, 23);
            btnLog.TabIndex = 1;
            btnLog.UseVisualStyleBackColor = false;
            btnLog.Click += btnLog_Click;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = SystemColors.InactiveCaptionText;
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.ForeColor = SystemColors.Window;
            txtUsername.Location = new Point(335, 175);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(270, 16);
            txtUsername.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.BackColor = SystemColors.InactiveCaptionText;
            txtEmail.BorderStyle = BorderStyle.None;
            txtEmail.ForeColor = SystemColors.Window;
            txtEmail.Location = new Point(637, 173);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(224, 16);
            txtEmail.TabIndex = 3;
            // 
            // txtContactNo
            // 
            txtContactNo.BackColor = SystemColors.InactiveCaptionText;
            txtContactNo.BorderStyle = BorderStyle.None;
            txtContactNo.ForeColor = SystemColors.Window;
            txtContactNo.Location = new Point(342, 263);
            txtContactNo.Name = "txtContactNo";
            txtContactNo.Size = new Size(258, 16);
            txtContactNo.TabIndex = 4;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = SystemColors.InactiveCaptionText;
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.ForeColor = SystemColors.Window;
            txtPassword.Location = new Point(634, 266);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(225, 16);
            txtPassword.TabIndex = 5;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(txtPassword);
            Controls.Add(txtContactNo);
            Controls.Add(txtEmail);
            Controls.Add(txtUsername);
            Controls.Add(btnLog);
            Controls.Add(btnRegi);
            Name = "RegisterForm";
            Text = "RegisterForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegi;
        private Button btnLog;
        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtContactNo;
        private TextBox txtPassword;
    }
}