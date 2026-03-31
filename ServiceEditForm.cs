using cleandb1.Models; // Проверьте, что путь к моделям верный
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace cleandb1
{
    // ОБЯЗАТЕЛЬНО: partial и : Form
    public partial class ServiceEditForm : Form
    {
        private int? _serviceId;

        public ServiceEditForm(int? serviceId = null)
        {
            // Этот метод находится в файле Designer.cs
            InitializeComponent();

            _serviceId = serviceId;
            LoadCategories();

            if (_serviceId.HasValue)
            {
                this.Text = "Редактирование услуги";
                LoadServiceData();
            }
            else
            {
                this.Text = "Добавление новой услуги";
            }
        }

        private void LoadCategories()
        {
            using (var db = new CleanDB())
            {
                cmbCategory.DataSource = db.Categories.ToList();
                cmbCategory.DisplayMember = "Name";
                cmbCategory.ValueMember = "Id";
            }
        }

        private void LoadServiceData()
        {
            using (var db = new CleanDB())
            {
                var service = db.Services.Find(_serviceId);
                if (service != null)
                {
                    txtName.Text = service.Name;
                    txtPrice.Text = service.Price.ToString();
                    txtDesc.Text = service.Description;
                    cmbCategory.SelectedValue = service.CategoryId;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
        
            if (string.IsNullOrWhiteSpace(txtName.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Заполните корректно название и цену!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var db = new CleanDB())
            {
                Service service;
                if (_serviceId.HasValue)
                {
                    service = db.Services.Find(_serviceId);
                }
                else
                {
                    service = new Service();
                    db.Services.Add(service);
                }

                service.Name = txtName.Text;
                service.Price = price;
                service.Description = txtDesc.Text;
                service.CategoryId = (int)cmbCategory.SelectedValue;

                db.SaveChanges();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ServiceEditForm_Load(object sender, EventArgs e)
        {

        }
    }
}