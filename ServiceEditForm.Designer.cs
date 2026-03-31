namespace cleandb1
{
    partial class ServiceEditForm
    {
        private System.ComponentModel.IContainer components = null;

        // Поля должны быть private или protected внутри класса
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            pnlHeader = new Panel();
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblDesc = new Label();
            txtDesc = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(45, 52, 54);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(400, 53);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 184, 148);
            lblTitle.Location = new Point(15, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(146, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Данные услуги";
            // 
            // lblName
            // 
            lblName.Location = new Point(20, 71);
            lblName.Name = "lblName";
            lblName.Size = new Size(100, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Название услуги:";
            // 
            // txtName
            // 
            txtName.Location = new Point(20, 88);
            txtName.Name = "txtName";
            txtName.Size = new Size(360, 23);
            txtName.TabIndex = 2;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(20, 124);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(100, 20);
            lblPrice.TabIndex = 3;
            lblPrice.Text = "Стоимость (руб):";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(20, 141);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(170, 23);
            txtPrice.TabIndex = 4;
            // 
            // lblCategory
            // 
            lblCategory.Location = new Point(210, 124);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(100, 20);
            lblCategory.TabIndex = 5;
            lblCategory.Text = "Категория:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(210, 141);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(170, 23);
            cmbCategory.TabIndex = 6;
            // 
            // lblDesc
            // 
            lblDesc.Location = new Point(20, 176);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(100, 20);
            lblDesc.TabIndex = 7;
            lblDesc.Text = "Описание услуги:";
            // 
            // txtDesc
            // 
            txtDesc.Location = new Point(20, 194);
            txtDesc.Multiline = true;
            txtDesc.Name = "txtDesc";
            txtDesc.Size = new Size(360, 89);
            txtDesc.TabIndex = 8;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(0, 184, 148);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(20, 300);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(170, 35);
            btnSave.TabIndex = 9;
            btnSave.Text = "СОХРАНИТЬ";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(214, 48, 49);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(210, 300);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(170, 35);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "ОТМЕНА";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // ServiceEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 242, 246);
            ClientSize = new Size(400, 362);
            Controls.Add(pnlHeader);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblPrice);
            Controls.Add(txtPrice);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "ServiceEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Load += ServiceEditForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}