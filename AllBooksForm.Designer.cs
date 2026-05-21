namespace BookNest
{
    partial class AllBooksForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AllBooksForm));
            logoutBtn = new Button();
            backBtn = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            SuspendLayout();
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
            logoutBtn.Location = new Point(12, 526);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(55, 35);
            logoutBtn.TabIndex = 1;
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
            backBtn.Location = new Point(894, 511);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(38, 38);
            backBtn.TabIndex = 2;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(84, 132);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(781, 343);
            flowLayoutPanel1.TabIndex = 3;
            // 
            // AllBooksForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Name = "AllBooksForm";
            Text = "AllBooksForm";
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvAllBooks;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button logoutBtn;
        private Button backBtn;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}