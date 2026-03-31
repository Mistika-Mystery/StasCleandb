using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using cleandb1.Models;

namespace cleandb1
{
    public partial class MyOrdersForm : Form
    {
        public MyOrdersForm()
        {
            InitializeComponent();
            SetupColumns();
            LoadUserOrders();
        }

        private void SetupColumns()
        {
            listViewMyOrders.Columns.Clear();
            listViewMyOrders.Columns.Add("№ Заказа", 80);
            listViewMyOrders.Columns.Add("Дата", 120);
            listViewMyOrders.Columns.Add("Услуга", 200);
            listViewMyOrders.Columns.Add("Сумма", 100);
            listViewMyOrders.Columns.Add("Статус", 120);
        }

        private void LoadUserOrders()
        {
            listViewMyOrders.Items.Clear();

            try
            {
                using (var db = new CleanDB())
                {
                    // Загружаем заказы текущего пользователя со всеми связями
                    var orders = db.Orders
                        .Include(o => o.Status)
                        .Include(o => o.OrderDetails)
                            .ThenInclude(od => od.Service)
                        .Where(o => o.UserId == CurrentUser.User.Id) // Фильтр по ID
                        .OrderByDescending(o => o.CreatedAt)
                        .ToList();

                    foreach (var order in orders)
                    {
                        var item = new ListViewItem(order.Id.ToString());
                        item.SubItems.Add(order.CreatedAt.ToString("dd.MM.yyyy HH:mm"));

                        // Берем название первой услуги в закабе
                        var serviceName = order.OrderDetails.FirstOrDefault()?.Service?.Name ?? "Н/Д";
                        item.SubItems.Add(serviceName);

                        item.SubItems.Add($"{order.TotalAmount:N0} руб.");
                        item.SubItems.Add(order.Status?.Name ?? "В обработке");

                        listViewMyOrders.Items.Add(item);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке заказов: {ex.Message}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e) => this.Close();
    }
}