namespace BookNest
{
    partial class SubscriptionForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SubscriptionForm));
            basicBtn = new Button();
            btnPro = new Button();
            btnSave = new Button();
            labelStatus = new Label();
            logoutBtn = new Button();
            backBtn = new Button();
            SuspendLayout();
            // 
            // basicBtn
            // 
            basicBtn.BackColor = Color.Transparent;
            basicBtn.BackgroundImageLayout = ImageLayout.Stretch;
            basicBtn.FlatAppearance.BorderSize = 0;
            basicBtn.FlatAppearance.MouseDownBackColor = Color.Transparent;
            basicBtn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            basicBtn.FlatStyle = FlatStyle.Flat;
            basicBtn.Location = new Point(168, 298);
            basicBtn.Name = "basicBtn";
            basicBtn.Size = new Size(122, 21);
            basicBtn.TabIndex = 0;
            basicBtn.UseVisualStyleBackColor = false;
            basicBtn.Click += basicBtn_Click;
            // 
            // btnPro
            // 
            btnPro.BackColor = Color.Transparent;
            btnPro.BackgroundImageLayout = ImageLayout.Stretch;
            btnPro.FlatAppearance.BorderSize = 0;
            btnPro.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnPro.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnPro.FlatStyle = FlatStyle.Flat;
            btnPro.Location = new Point(644, 298);
            btnPro.Name = "btnPro";
            btnPro.Size = new Size(123, 23);
            btnPro.TabIndex = 1;
            btnPro.UseVisualStyleBackColor = false;
            btnPro.Click += btnPro_Click_1;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSave.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(432, 497);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(102, 29);
            btnSave.TabIndex = 2;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // labelStatus
            // 
            labelStatus.AutoSize = true;
            labelStatus.BackColor = Color.Transparent;
            labelStatus.FlatStyle = FlatStyle.Flat;
            labelStatus.Location = new Point(456, 391);
            labelStatus.Name = "labelStatus";
            labelStatus.Size = new Size(0, 15);
            labelStatus.TabIndex = 3;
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
            logoutBtn.Location = new Point(5, 524);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(40, 32);
            logoutBtn.TabIndex = 4;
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
            backBtn.Location = new Point(886, 526);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(46, 29);
            backBtn.TabIndex = 5;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // SubscriptionForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(labelStatus);
            Controls.Add(btnSave);
            Controls.Add(btnPro);
            Controls.Add(basicBtn);
            Name = "SubscriptionForm";
            Text = "SubscriptionForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button basicBtn;
        private Button btnPro;
        private Button btnSave;
        private Label labelStatus;
        private Button logoutBtn;
        private Button backBtn;
    }
}