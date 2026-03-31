namespace cleandb1
{
    partial class AdminUsersForm
    {
        private System.ComponentModel.IContainer components = null;

        // Элементы управления
        private System.Windows.Forms.ListView listViewUsers;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.ComboBox cmbRoles;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblRole;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            listViewUsers = new System.Windows.Forms.ListView();
            pnlEdit = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            txtLogin = new System.Windows.Forms.TextBox();
            txtPassword = new System.Windows.Forms.TextBox();
            cmbRoles = new System.Windows.Forms.ComboBox();
            btnAddUser = new System.Windows.Forms.Button();
            btnDeleteUser = new System.Windows.Forms.Button();
            lblFullName = new System.Windows.Forms.Label();
            lblLogin = new System.Windows.Forms.Label();
            lblPassword = new System.Windows.Forms.Label();
            lblRole = new System.Windows.Forms.Label();
            pnlEdit.SuspendLayout();
            SuspendLayout();
            // 
            // listViewUsers
            // 
            listViewUsers.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewUsers.FullRowSelect = true;
            listViewUsers.GridLines = true;
            listViewUsers.Location = new System.Drawing.Point(0, 0);
            listViewUsers.Name = "listViewUsers";
            listViewUsers.Size = new System.Drawing.Size(550, 450);
            listViewUsers.TabIndex = 0;
            listViewUsers.UseCompatibleStateImageBehavior = false;
            listViewUsers.View = System.Windows.Forms.View.Details;
            // 
            // pnlEdit
            // 
            pnlEdit.BackColor = System.Drawing.Color.White;
            pnlEdit.Controls.Add(lblRole);
            pnlEdit.Controls.Add(lblPassword);
            pnlEdit.Controls.Add(lblLogin);
            pnlEdit.Controls.Add(lblFullName);
            pnlEdit.Controls.Add(btnDeleteUser);
            pnlEdit.Controls.Add(btnAddUser);
            pnlEdit.Controls.Add(cmbRoles);
            pnlEdit.Controls.Add(txtPassword);
            pnlEdit.Controls.Add(txtLogin);
            pnlEdit.Controls.Add(txtFullName);
            pnlEdit.Controls.Add(lblTitle);
            pnlEdit.Dock = System.Windows.Forms.DockStyle.Right;
            pnlEdit.Location = new System.Drawing.Point(550, 0);
            pnlEdit.Name = "pnlEdit";
            pnlEdit.Padding = new System.Windows.Forms.Padding(20);
            pnlEdit.Size = new System.Drawing.Size(250, 450);
            pnlEdit.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(127, 21);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Новый аккаунт";
            // 
            // lblFullName
            // 
            lblFullName.Location = new System.Drawing.Point(20, 60);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(210, 15);
            lblFullName.Text = "ФИО:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(20, 78);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(210, 23);
            // 
            // lblLogin
            // 
            lblLogin.Location = new System.Drawing.Point(20, 115);
            lblLogin.Name = "lblLogin";
            lblLogin.Size = new System.Drawing.Size(210, 15);
            lblLogin.Text = "Логин:";
            // 
            // txtLogin
            // 
            txtLogin.Location = new System.Drawing.Point(20, 133);
            txtLogin.Name = "txtLogin";
            txtLogin.Size = new System.Drawing.Size(210, 23);
            // 
            // lblPassword
            // 
            lblPassword.Location = new System.Drawing.Point(20, 170);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(210, 15);
            lblPassword.Text = "Пароль:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(20, 188);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(210, 23);
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblRole
            // 
            lblRole.Location = new System.Drawing.Point(20, 225);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(210, 15);
            lblRole.Text = "Роль:";
            // 
            // cmbRoles
            // 
            cmbRoles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRoles.Location = new System.Drawing.Point(20, 243);
            cmbRoles.Name = "cmbRoles";
            cmbRoles.Size = new System.Drawing.Size(210, 23);
            // 
            // btnAddUser
            // 
            btnAddUser.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnAddUser.ForeColor = System.Drawing.Color.White;
            btnAddUser.Location = new System.Drawing.Point(20, 290);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new System.Drawing.Size(210, 40);
            btnAddUser.Text = "СОЗДАТЬ";
            btnAddUser.UseVisualStyleBackColor = false;
            btnAddUser.Click += new System.EventHandler(btnAddUser_Click);
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(214, 48, 49);
            btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnDeleteUser.ForeColor = System.Drawing.Color.White;
            btnDeleteUser.Location = new System.Drawing.Point(20, 340);
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new System.Drawing.Size(210, 40);
            btnDeleteUser.Text = "УДАЛИТЬ ВЫБРАННОГО";
            btnDeleteUser.UseVisualStyleBackColor = false;
            btnDeleteUser.Click += new System.EventHandler(btnDeleteUser_Click);
            // 
            // AdminUsersForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 450);
            Controls.Add(listViewUsers);
            Controls.Add(pnlEdit);
            Name = "AdminUsersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Управление персоналом и клиентами";
            pnlEdit.ResumeLayout(false);
            pnlEdit.PerformLayout();
            ResumeLayout(false);
        }
    }
}