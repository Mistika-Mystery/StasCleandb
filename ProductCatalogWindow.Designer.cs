namespace cleandb1
{
    partial class ProductCatalogWindow
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cmbSort;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Label lblSort;
        // Основные элементы
        private System.Windows.Forms.ListView listViewServices;
        private System.Windows.Forms.ImageList imageListServices;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader colCategory;
        private System.Windows.Forms.ColumnHeader colPrice;
        private System.Windows.Forms.ColumnHeader colDesc;

        // Верхняя панель и кнопки действий
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnRefresh;

        // Боковая панель навигации (Новая)
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Button btnNavCatalog;
        private System.Windows.Forms.Button btnNavOrders;
        private System.Windows.Forms.Button btnNavUsers;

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
            components = new System.ComponentModel.Container();
            listViewServices = new ListView();
            colName = new ColumnHeader();
            colPrice = new ColumnHeader();
            colCategory = new ColumnHeader();
            colDesc = new ColumnHeader();
            imageListServices = new ImageList(components);
            pnlTop = new Panel();
            lblHeader = new Label();
            btnAdd = new Button();
            btnDelete = new Button();
            btnRefresh = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblSort = new Label();
            cmbSort = new ComboBox();
            pnlSidebar = new Panel();
            btnNavUsers = new Button();
            btnNavCatalog = new Button();
            btnNavOrders = new Button();
            lblLogo = new Label();
            pnlTop.SuspendLayout();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // listViewServices
            // 
            listViewServices.BackColor = Color.White;
            listViewServices.BorderStyle = BorderStyle.None;
            listViewServices.Columns.AddRange(new ColumnHeader[] { colName, colPrice, colCategory, colDesc });
            listViewServices.Dock = DockStyle.Fill;
            listViewServices.Font = new Font("Segoe UI", 11F);
            listViewServices.ForeColor = Color.FromArgb(45, 52, 54);
            listViewServices.FullRowSelect = true;
            listViewServices.GridLines = true;
            listViewServices.Location = new Point(220, 80);
            listViewServices.Name = "listViewServices";
            listViewServices.Size = new Size(1479, 746);
            listViewServices.SmallImageList = imageListServices;
            listViewServices.TabIndex = 1;
            listViewServices.UseCompatibleStateImageBehavior = false;
            listViewServices.View = View.Details;
            listViewServices.SelectedIndexChanged += listViewServices_SelectedIndexChanged;
            listViewServices.MouseDoubleClick += listViewServices_MouseDoubleClick;
            // 
            // colName
            // 
            colName.Text = "Услуга";
            colName.Width = 250;
            // 
            // colPrice
            // 
            colPrice.Text = "Цена, руб.";
            colPrice.TextAlign = HorizontalAlignment.Right;
            colPrice.Width = 100;
            // 
            // colCategory
            // 
            colCategory.Text = "Категория";
            colCategory.Width = 150;
            // 
            // colDesc
            // 
            colDesc.Text = "Описание";
            colDesc.Width = 260;
            // 
            // imageListServices
            // 
            imageListServices.ColorDepth = ColorDepth.Depth32Bit;
            imageListServices.ImageSize = new Size(64, 64);
            imageListServices.TransparentColor = Color.Transparent;
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.White;
            pnlTop.Controls.Add(lblHeader);
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnDelete);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblSort);
            pnlTop.Controls.Add(cmbSort);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(220, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1479, 80);
            pnlTop.TabIndex = 2;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(45, 52, 54);
            lblHeader.Location = new Point(15, 24);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(159, 30);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Каталог услуг";
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(0, 184, 148);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(1334, 24);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ ДОБАВИТЬ";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(214, 48, 49);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(1082, 24);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 40);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "УДАЛИТЬ";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(99, 110, 114);
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(1208, 24);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 40);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "ОБНОВИТЬ";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(624, 15);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(45, 15);
            lblSearch.TabIndex = 3;
            lblSearch.Text = "Поиск:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(624, 33);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Введите название...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSort
            // 
            lblSort.AutoSize = true;
            lblSort.Location = new Point(864, 15);
            lblSort.Name = "lblSort";
            lblSort.Size = new Size(76, 15);
            lblSort.TabIndex = 5;
            lblSort.Text = "Сортировка:";
            // 
            // cmbSort
            // 
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.FormattingEnabled = true;
            cmbSort.Items.AddRange(new object[] { "Без сортировки", "По алфавиту (А-Я)", "По алфавиту (Я-А)", "Сначала дешевые", "Сначала дорогие" });
            cmbSort.Location = new Point(864, 33);
            cmbSort.Name = "cmbSort";
            cmbSort.Size = new Size(160, 23);
            cmbSort.TabIndex = 6;
            cmbSort.SelectedIndexChanged += cmbSort_SelectedIndexChanged;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(45, 52, 54);
            pnlSidebar.Controls.Add(btnNavUsers);
            pnlSidebar.Controls.Add(btnNavCatalog);
            pnlSidebar.Controls.Add(btnNavOrders);
            pnlSidebar.Controls.Add(lblLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 826);
            pnlSidebar.TabIndex = 3;
            // 
            // btnNavUsers
            // 
            btnNavUsers.Dock = DockStyle.Top;
            btnNavUsers.FlatAppearance.BorderSize = 0;
            btnNavUsers.FlatStyle = FlatStyle.Flat;
            btnNavUsers.Font = new Font("Segoe UI", 11F);
            btnNavUsers.ForeColor = Color.White;
            btnNavUsers.Location = new Point(0, 180);
            btnNavUsers.Name = "btnNavUsers";
            btnNavUsers.Padding = new Padding(20, 0, 0, 0);
            btnNavUsers.Size = new Size(220, 50);
            btnNavUsers.TabIndex = 3;
            btnNavUsers.Text = "👥 Пользователи";
            btnNavUsers.TextAlign = ContentAlignment.MiddleLeft;
            btnNavUsers.UseVisualStyleBackColor = true;
            // 
            // btnNavCatalog
            // 
            btnNavCatalog.BackColor = Color.FromArgb(0, 184, 148);
            btnNavCatalog.Dock = DockStyle.Top;
            btnNavCatalog.FlatAppearance.BorderSize = 0;
            btnNavCatalog.FlatStyle = FlatStyle.Flat;
            btnNavCatalog.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnNavCatalog.ForeColor = Color.White;
            btnNavCatalog.Location = new Point(0, 130);
            btnNavCatalog.Name = "btnNavCatalog";
            btnNavCatalog.Padding = new Padding(20, 0, 0, 0);
            btnNavCatalog.Size = new Size(220, 50);
            btnNavCatalog.TabIndex = 2;
            btnNavCatalog.Text = "📋 Каталог услуг";
            btnNavCatalog.TextAlign = ContentAlignment.MiddleLeft;
            btnNavCatalog.UseVisualStyleBackColor = false;
            // 
            // btnNavOrders
            // 
            btnNavOrders.Dock = DockStyle.Top;
            btnNavOrders.FlatAppearance.BorderSize = 0;
            btnNavOrders.FlatStyle = FlatStyle.Flat;
            btnNavOrders.Font = new Font("Segoe UI", 11F);
            btnNavOrders.ForeColor = Color.White;
            btnNavOrders.Location = new Point(0, 80);
            btnNavOrders.Name = "btnNavOrders";
            btnNavOrders.Padding = new Padding(20, 0, 0, 0);
            btnNavOrders.Size = new Size(220, 50);
            btnNavOrders.TabIndex = 1;
            btnNavOrders.Text = "📦 Заказы";
            btnNavOrders.TextAlign = ContentAlignment.MiddleLeft;
            btnNavOrders.UseVisualStyleBackColor = true;
            btnNavOrders.Click += btnNavOrders_Click;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.FromArgb(0, 184, 148);
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(220, 80);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ЧИСТОТА\nИ ПОРЯДОК";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProductCatalogWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 242, 246);
            ClientSize = new Size(1699, 826);
            Controls.Add(listViewServices);
            Controls.Add(pnlTop);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 500);
            Name = "ProductCatalogWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Панель управления — Чистота и Порядок";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }
        private Label lblHeader;
    }
}