namespace cleandb1
{
    partial class MyOrdersForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListView listViewMyOrders;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClose;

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
            listViewMyOrders = new System.Windows.Forms.ListView();
            pnlHeader = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            btnClose = new System.Windows.Forms.Button();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // listViewMyOrders
            // 
            listViewMyOrders.BackColor = System.Drawing.Color.White;
            listViewMyOrders.BorderStyle = System.Windows.Forms.BorderStyle.None;
            listViewMyOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            listViewMyOrders.Font = new System.Drawing.Font("Segoe UI", 10F);
            listViewMyOrders.FullRowSelect = true;
            listViewMyOrders.GridLines = true;
            listViewMyOrders.Location = new System.Drawing.Point(0, 70);
            listViewMyOrders.Name = "listViewMyOrders";
            listViewMyOrders.Size = new System.Drawing.Size(650, 380);
            listViewMyOrders.TabIndex = 0;
            listViewMyOrders.UseCompatibleStateImageBehavior = false;
            listViewMyOrders.View = System.Windows.Forms.View.Details;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(45, 52, 54); // Темный стиль как в Sidebar
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new System.Drawing.Size(650, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(20, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(161, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Мои Заказы";
            // 
            // btnClose
            // 
            btnClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            btnClose.BackColor = System.Drawing.Color.FromArgb(214, 48, 49); // Красный акцент
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            btnClose.ForeColor = System.Drawing.Color.White;
            btnClose.Location = new System.Drawing.Point(540, 18);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(90, 35);
            btnClose.TabIndex = 1;
            btnClose.Text = "ЗАКРЫТЬ";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // MyOrdersForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(241, 242, 246);
            ClientSize = new System.Drawing.Size(650, 450);
            Controls.Add(listViewMyOrders);
            Controls.Add(pnlHeader);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MyOrdersForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "История заказов";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }
    }
}