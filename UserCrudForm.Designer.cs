namespace BookNest
{
    partial class UserCrudForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserCrudForm));
            textUsername = new TextBox();
            textEmail = new TextBox();
            textContact = new TextBox();
            textPassword = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            textSearch = new TextBox();
            btnSearch = new Button();
            dgvUsers = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            logoutBtn = new Button();
            backBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // textUsername
            // 
            textUsername.BackColor = SystemColors.InactiveCaptionText;
            textUsername.BorderStyle = BorderStyle.None;
            textUsername.ForeColor = SystemColors.Window;
            textUsername.Location = new Point(164, 129);
            textUsername.Name = "textUsername";
            textUsername.Size = new Size(205, 16);
            textUsername.TabIndex = 0;
            // 
            // textEmail
            // 
            textEmail.BackColor = Color.Black;
            textEmail.BorderStyle = BorderStyle.None;
            textEmail.ForeColor = SystemColors.Window;
            textEmail.Location = new Point(164, 176);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(205, 16);
            textEmail.TabIndex = 1;
            // 
            // textContact
            // 
            textContact.BackColor = SystemColors.MenuText;
            textContact.BorderStyle = BorderStyle.None;
            textContact.ForeColor = SystemColors.Window;
            textContact.Location = new Point(164, 219);
            textContact.Name = "textContact";
            textContact.Size = new Size(205, 16);
            textContact.TabIndex = 2;
            // 
            // textPassword
            // 
            textPassword.BackColor = SystemColors.InfoText;
            textPassword.BorderStyle = BorderStyle.None;
            textPassword.ForeColor = SystemColors.Window;
            textPassword.Location = new Point(164, 269);
            textPassword.Name = "textPassword";
            textPassword.Size = new Size(205, 16);
            textPassword.TabIndex = 3;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Transparent;
            btnSave.BackgroundImageLayout = ImageLayout.Stretch;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSave.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(198, 342);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 18);
            btnSave.TabIndex = 4;
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Transparent;
            btnClear.BackgroundImageLayout = ImageLayout.Stretch;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnClear.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Location = new Point(59, 496);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(81, 23);
            btnClear.TabIndex = 5;
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Transparent;
            btnUpdate.BackgroundImageLayout = ImageLayout.Stretch;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnUpdate.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Location = new Point(450, 496);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(93, 23);
            btnUpdate.TabIndex = 6;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Transparent;
            btnDelete.BackgroundImageLayout = ImageLayout.Stretch;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnDelete.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(671, 497);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(96, 23);
            btnDelete.TabIndex = 7;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // textSearch
            // 
            textSearch.BackColor = Color.WhiteSmoke;
            textSearch.BorderStyle = BorderStyle.None;
            textSearch.Location = new Point(626, 53);
            textSearch.Multiline = true;
            textSearch.Name = "textSearch";
            textSearch.Size = new Size(232, 28);
            textSearch.TabIndex = 8;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.Transparent;
            btnSearch.BackgroundImageLayout = ImageLayout.Stretch;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(842, 53);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(54, 28);
            btnSearch.TabIndex = 9;
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.BackgroundColor = SystemColors.ControlLightLight;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { Column1, Username, Column2, Column3, Column4 });
            dgvUsers.Location = new Point(379, 124);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.Size = new Size(543, 170);
            dgvUsers.TabIndex = 10;
            // 
            // Column1
            // 
            Column1.HeaderText = "UserId";
            Column1.Name = "Column1";
            // 
            // Username
            // 
            Username.HeaderText = "Username";
            Username.Name = "Username";
            // 
            // Column2
            // 
            Column2.HeaderText = "Email";
            Column2.Name = "Column2";
            // 
            // Column3
            // 
            Column3.HeaderText = "Contact";
            Column3.Name = "Column3";
            // 
            // Column4
            // 
            Column4.HeaderText = "Password";
            Column4.Name = "Column4";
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
            logoutBtn.Location = new Point(26, 528);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(46, 24);
            logoutBtn.TabIndex = 11;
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
            backBtn.Location = new Point(887, 513);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(39, 32);
            backBtn.TabIndex = 12;
            backBtn.UseVisualStyleBackColor = false;
            backBtn.Click += backBtn_Click;
            // 
            // UserCrudForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(944, 561);
            Controls.Add(backBtn);
            Controls.Add(logoutBtn);
            Controls.Add(dgvUsers);
            Controls.Add(btnSearch);
            Controls.Add(textSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnClear);
            Controls.Add(btnSave);
            Controls.Add(textPassword);
            Controls.Add(textContact);
            Controls.Add(textEmail);
            Controls.Add(textUsername);
            DoubleBuffered = true;
            Name = "UserCrudForm";
            Text = "UserCrudForm";
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textUsername;
        private TextBox textEmail;
        private TextBox textContact;
        private TextBox textPassword;
        private Button btnSave;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox textSearch;
        private Button btnSearch;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private Button logoutBtn;
        private Button backBtn;
    }
}