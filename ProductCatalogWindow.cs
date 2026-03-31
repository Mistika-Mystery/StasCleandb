using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using cleandb1.Models;

namespace cleandb1
{
    public partial class ProductCatalogWindow : Form
    {
        private Button btnCreateOrder;

        public ProductCatalogWindow()
        {
            InitializeComponent();
            SetupCreateOrderButton();
            ApplyPermissions();
            LoadDataFromDatabase();

            // Блок для перехода в "Мои заказы" (уже есть у тебя)
            if (btnNavOrders != null)
            {
                // УДАЛЕНО: btnNavOrders.Click -= btnNavOrders_Click; (так как метода нет)
                btnNavOrders.Click += (s, e) =>
                {
                    try
                    {
                        // Открываем форму заказов
                        new MyOrdersForm().ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка заказов: {ex.Message}");
                    }
                };
                btnNavOrders.Cursor = Cursors.Hand;
                btnNavOrders.Enabled = true;
            }

            // --- БЛОК ПОЛЬЗОВАТЕЛЕЙ ---
            if (btnNavUsers != null)
            {
                // УДАЛЕНО: btnNavUsers.Click -= btnNavUsers_Click; (так как метода нет)
                btnNavUsers.Click += (s, e) =>
                {
                    try
                    {
                        // Открываем форму управления пользователями
                        AdminUsersForm adminForm = new AdminUsersForm();
                        adminForm.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось открыть управление пользователями: {ex.Message}");
                    }
                };
                btnNavUsers.Cursor = Cursors.Hand;
            }
        }

        private void SetupCreateOrderButton()
        {
            btnCreateOrder = new Button();
            btnCreateOrder.Text = "🛒 ЗАКАЗАТЬ";
            btnCreateOrder.BackColor = Color.FromArgb(0, 184, 148);
            btnCreateOrder.ForeColor = Color.White;
            btnCreateOrder.FlatStyle = FlatStyle.Flat;
            btnCreateOrder.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnCreateOrder.Size = new Size(130, 40);
            btnCreateOrder.Location = new Point(430, 20);
            btnCreateOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCreateOrder.Click += btnCreateOrder_Click;
            pnlTop.Controls.Add(btnCreateOrder);
        }

        private void ApplyPermissions()
        {
            var user = CurrentUser.User;
            if (user == null) return;

            // Определяем роли по ID из твоей БД
            bool isAdmin = user.RoleId == 3;
            bool isManager = user.RoleId == 2;
            bool isClient = user.RoleId == 1;

            // --- ДОБАВЛЕНИЕ (Create) ---
            // Менеджер (2) и Админ (3) могут добавлять
            btnAdd.Visible = isAdmin || isManager;

            // --- УДАЛЕНИЕ (Delete) ---
            // ТОЛЬКО Админ (3) может удалять. Менеджеру (2) кнопка не видна.
            btnDelete.Visible = isAdmin;

            // --- НАВИГАЦИЯ ---
            // Пользователи только для Админа
            btnNavUsers.Visible = isAdmin;
            // Заказы видят и Админ, и Менеджер
            btnNavOrders.Visible = isAdmin || isManager;

            // --- РЕДАКТИРОВАНИЕ (Update) ---
            // Если у тебя есть кнопка "Изменить", управляй её видимостью так же
            // btnEdit.Visible = isAdmin || isManager;

            // Заголовок для наглядности
            string roleName = isAdmin ? "Админ" : (isManager ? "Менеджер" : "Клиент");
            lblHeader.Text = $"Панель: {user.FullName} [{roleName}]";
        }
        // --- МЕТОД СОЗДАНИЯ ЗАКАЗА ---
        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (listViewServices.SelectedItems.Count == 0)
            {
                MessageBox.Show("Выберите услугу из списка!", "Внимание");
                return;
            }

            var selectedItem = listViewServices.SelectedItems[0];
            int serviceId = (int)selectedItem.Tag;
            string serviceName = selectedItem.Text;

            // Получаем цену услуги из колонки
            string priceRaw = selectedItem.SubItems[1].Text.Replace(" руб.", "").Replace(" ", "");
            decimal price = decimal.Parse(priceRaw);

            var confirm = MessageBox.Show($"Оформить заказ на услугу: {serviceName}?", "Заказ", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using (var db = new CleanDB())
                    {
                        // 1. Создаем заказ (используем ваши поля CreatedAt и TotalAmount)
                        var newOrder = new Order
                        {
                            UserId = CurrentUser.User.Id,
                            CreatedAt = DateTime.Now, // ПРАВИЛЬНОЕ ИМЯ ИЗ ВАШЕЙ МОДЕЛИ
                            StatusId = 1,             // ID статуса "Новый"
                            TotalAmount = price       // Сумма заказа
                        };
                        db.Orders.Add(newOrder);
                        db.SaveChanges();

                        // 2. Создаем детали заказа
                        var detail = new OrderDetail
                        {
                            OrderId = newOrder.Id,
                            ServiceId = serviceId,
                            Quantity = 1,
                            PriceAtOrder = price
                        };
                        db.OrderDetails.Add(detail);
                        db.SaveChanges();

                        MessageBox.Show("Заказ успешно создан!");
                    }
                }
                catch (Exception ex)
                {
                    // Копируйте сюда новый код:
                    var innerMsg = ex.InnerException != null ? ex.InnerException.Message : "";
                    MessageBox.Show($"Ошибка при оформлении: {ex.Message} {innerMsg}");
                }
            }
        }

        // --- МЕТОД ЗАГРУЗКИ ЗАКАЗОВ ---
        private void LoadOrders()
        {
            listViewServices.Items.Clear();
            listViewServices.Columns.Clear();
            listViewServices.Columns.Add("№", 50);
            listViewServices.Columns.Add("Дата создания", 120); // Поменял заголовок для ясности
            listViewServices.Columns.Add("Сумма", 100);
            listViewServices.Columns.Add("Статус", 130);

            try
            {
                using (var db = new CleanDB())
                {
                    var currentUser = CurrentUser.User;

                    // Загружаем заказы вместе со статусом (OrderStatus)
                    var query = db.Orders.Include(o => o.Status).AsQueryable();

                    // Если не админ — только свои
                    if (currentUser.RoleId != 3)
                    {
                        query = query.Where(o => o.UserId == currentUser.Id);
                    }

                    var orders = query.OrderByDescending(o => o.CreatedAt).ToList();

                    foreach (var order in orders)
                    {
                        ListViewItem item = new ListViewItem(order.Id.ToString());

                        // Используем CreatedAt
                        item.SubItems.Add(order.CreatedAt.ToShortDateString());

                        // Добавляем сумму
                        item.SubItems.Add($"{order.TotalAmount:N0} руб.");

                        // Выводим имя статуса (Name или Title — проверьте в OrderStatus.cs)
                        item.SubItems.Add(order.Status?.Name ?? "Новый");

                        listViewServices.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void btnNavOrders_Click(object sender, EventArgs e)
        {
            LoadOrders();
            btnNavOrders.BackColor = Color.FromArgb(0, 184, 148);
            btnNavCatalog.BackColor = Color.Transparent;
        }

        private void btnNavCatalog_Click(object sender, EventArgs e)
        {
            // Возвращаем колонки каталога
            listViewServices.Columns.Clear();
            listViewServices.Columns.Add("Название", 200);
            listViewServices.Columns.Add("Цена", 100);
            listViewServices.Columns.Add("Категория", 150);
            listViewServices.Columns.Add("Описание", 300);

            LoadDataFromDatabase();
            btnNavCatalog.BackColor = Color.FromArgb(0, 184, 148);
            btnNavOrders.BackColor = Color.Transparent;
        }

        // --- ВАШИ ОСТАЛЬНЫЕ МЕТОДЫ (БЕЗ ИЗМЕНЕНИЙ) ---

        private void LoadDataFromDatabase()
        {
            listViewServices.Items.Clear();
            imageListServices.Images.Clear();
            try
            {
                using (var db = new CleanDB())
                {
                    var query = db.Services.Include(s => s.Category).AsQueryable();
                    if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                    {
                        string search = txtSearch.Text.ToLower();
                        query = query.Where(s => s.Name.ToLower().Contains(search));
                    }

                    var services = query.ToList();

                    switch (cmbSort.SelectedIndex)
                    {
                        case 1: services = services.OrderBy(s => s.Name).ToList(); break;
                        case 2: services = services.OrderByDescending(s => s.Name).ToList(); break;
                        case 3: services = services.OrderBy(s => s.Price).ToList(); break;
                        case 4: services = services.OrderByDescending(s => s.Price).ToList(); break;
                    }

                    foreach (var service in services)
                    {
                        ListViewItem item = new ListViewItem(service.Name);
                        item.SubItems.Add($"{service.Price:N0} руб.");
                        item.SubItems.Add(service.Category?.Name ?? "Общая категория");
                        item.SubItems.Add(service.Description ?? "Описание не указано");
                        item.Tag = service.Id;
                        LoadServiceImage(service, item);
                        listViewServices.Items.Add(item);
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadDataFromDatabase();
        private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadDataFromDatabase();

        private void LoadServiceImage(Service service, ListViewItem item)
        {
            if (!string.IsNullOrEmpty(service.ImagePath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, service.ImagePath);
                if (File.Exists(fullPath))
                {
                    try
                    {
                        using (var ms = new MemoryStream(File.ReadAllBytes(fullPath)))
                        {
                            imageListServices.Images.Add(service.Id.ToString(), Image.FromStream(ms));
                        }
                        item.ImageKey = service.Id.ToString();
                    }
                    catch { }
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadDataFromDatabase();

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (CurrentUser.User?.RoleId != 3 || listViewServices.SelectedItems.Count == 0) return;
            var selectedItem = listViewServices.SelectedItems[0];
            int serviceId = (int)selectedItem.Tag;
            if (MessageBox.Show($"Удалить '{selectedItem.Text}'?", "Вопрос", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var db = new CleanDB())
                {
                    if (db.OrderDetails.Any(od => od.ServiceId == serviceId))
                    {
                        MessageBox.Show("Услуга используется в заказах!");
                        return;
                    }
                    var service = db.Services.Find(serviceId);
                    if (service != null) { db.Services.Remove(service); db.SaveChanges(); LoadDataFromDatabase(); }
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (new ServiceEditForm().ShowDialog() == DialogResult.OK) LoadDataFromDatabase();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listViewServices.SelectedItems.Count > 0)
                if (new ServiceEditForm((int)listViewServices.SelectedItems[0].Tag).ShowDialog() == DialogResult.OK) LoadDataFromDatabase();
        }

        private void listViewServices_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (CurrentUser.User?.RoleId == 3 && listViewServices.SelectedItems.Count > 0)
                if (new ServiceEditForm((int)listViewServices.SelectedItems[0].Tag).ShowDialog() == DialogResult.OK) LoadDataFromDatabase();
        }

        private void listViewServices_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}