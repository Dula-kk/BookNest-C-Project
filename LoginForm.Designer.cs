namespace BookNest
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            txtUsernameLogin = new TextBox();
            txtPasswordLogin = new TextBox();
            btnLogin = new Button();
            btnRegi = new Button();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // txtUsernameLogin
            // 
            txtUsernameLogin.BackColor = SystemColors.InactiveCaptionText;
            txtUsernameLogin.BorderStyle = BorderStyle.None;
            txtUsernameLogin.ForeColor = SystemColors.Window;
            txtUsernameLogin.Location = new Point(341, 182);
            txtUsernameLogin.Name = "txtUsernameLogin";
            txtUsernameLogin.Size = new Size(255, 16);
            txtUsernameLogin.TabIndex = 0;
            // 
            // txtPasswordLogin
            // 
            txtPasswordLogin.BackColor = SystemColors.InactiveCaptionText;
            txtPasswordLogin.BorderStyle = BorderStyle.None;
            txtPasswordLogin.ForeColor = SystemColors.Window;
            txtPasswordLogin.Location = new Point(344, 274);
            txtPasswordLogin.Name = "txtPasswordLogin";
            txtPasswordLogin.Size = new Size(249, 16);
            txtPasswordLogin.TabIndex = 1;
            txtPasswordLogin.TextChanged += txtPasswordLogin_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Transparent;
            btnLogin.BackgroundImageLayout = ImageLayout.Stretch;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Algerian", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ButtonHighlight;
            btnLogin.Location = new Point(434, 377);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(94, 23);
            btnLogin.TabIndex = 2;
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // btnRegi
            // 
            btnRegi.BackColor = Color.Transparent;
            btnRegi.BackgroundImageLayout = ImageLayout.Stretch;
            btnRegi.FlatAppearance.BorderSize = 0;
            btnRegi.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnRegi.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnRegi.FlatStyle = FlatStyle.Flat;
            btnRegi.Font = new Font("Algerian", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegi.ForeColor = SystemColors.ControlLightLight;
            btnRegi.Location = new Point(526, 450);
            btnRegi.Name = "btnRegi";
            btnRegi.Size = new Size(86, 23);
            btnRegi.TabIndex = 3;
            btnRegi.UseVisualStyleBackColor = false;
            btnRegi.Click += btnRegi_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.AliceBlue;
            checkBox1.BackgroundImageLayout = ImageLayout.Stretch;
            checkBox1.FlatStyle = FlatStyle.Flat;
            checkBox1.Location = new Point(504, 320);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(105, 19);
            checkBox1.TabIndex = 4;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = false;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(checkBox1);
            Controls.Add(btnRegi);
            Controls.Add(btnLogin);
            Controls.Add(txtPasswordLogin);
            Controls.Add(txtUsernameLogin);
            Name = "LoginForm";
            Text = "LoginForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsernameLogin;
        private TextBox txtPasswordLogin;
        private Button btnLogin;
        private Button btnRegi;
        private CheckBox checkBox1;
    }
}