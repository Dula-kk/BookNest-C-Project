namespace BookNest
{
    partial class UserFeedback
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserFeedback));
            submitBtn = new Button();
            textBoxMessage = new TextBox();
            textBoxUsername = new TextBox();
            logoutBtn = new Button();
            backBtn = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // submitBtn
            // 
            submitBtn.BackColor = Color.Transparent;
            submitBtn.BackgroundImageLayout = ImageLayout.Stretch;
            submitBtn.FlatAppearance.BorderSize = 0;
            submitBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            submitBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            submitBtn.FlatStyle = FlatStyle.Flat;
            submitBtn.Location = new Point(193, 450);
            submitBtn.Name = "submitBtn";
            submitBtn.Size = new Size(107, 23);
            submitBtn.TabIndex = 0;
            submitBtn.UseVisualStyleBackColor = false;
            submitBtn.Click += submitBtn_Click;
            // 
            // textBoxMessage
            // 
            textBoxMessage.BorderStyle = BorderStyle.None;
            textBoxMessage.Location = new Point(65, 283);
            textBoxMessage.Multiline = true;
            textBoxMessage.Name = "textBoxMessage";
            textBoxMessage.Size = new Size(422, 93);
            textBoxMessage.TabIndex = 1;
            // 
            // textBoxUsername
            // 
            textBoxUsername.BorderStyle = BorderStyle.None;
            textBoxUsername.Location = new Point(63, 146);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(190, 16);
            textBoxUsername.TabIndex = 2;
            textBoxUsername.TextChanged += textBoxUsername_TextChanged;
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
            logoutBtn.Location = new Point(27, 526);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(40, 30);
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
            backBtn.Location = new Point(897, 526);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(35, 23);
            backBtn.TabIndex = 4;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = SystemColors.InactiveCaptionText;
            textBox1.Location = new Point(689, 188);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(126, 40);
            textBox1.TabIndex = 5;
            textBox1.Text = "Interface is clean and easy to navigate.";
            // 
            // textBox2
            // 
            textBox2.BorderStyle = BorderStyle.None;
            textBox2.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = SystemColors.InactiveCaptionText;
            textBox2.Location = new Point(744, 307);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(134, 40);
            textBox2.TabIndex = 6;
            textBox2.Text = "Search feature is lightining fast.";
            // 
            // textBox3
            // 
            textBox3.BorderStyle = BorderStyle.None;
            textBox3.Font = new Font("Yu Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.ForeColor = SystemColors.InactiveCaptionText;
            textBox3.Location = new Point(689, 405);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(126, 33);
            textBox3.TabIndex = 7;
            textBox3.Text = "Add My Shelf is very interesting feature.";
            // 
            // UserFeedback
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(textBoxUsername);
            Controls.Add(textBoxMessage);
            Controls.Add(submitBtn);
            Name = "UserFeedback";
            Text = "UserFeedback";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button submitBtn;
        private TextBox textBoxMessage;
        private TextBox textBoxUsername;
        private Button logoutBtn;
        private Button backBtn;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
    }
}