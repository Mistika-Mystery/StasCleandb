using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using cleandb1.Models;

namespace cleandb1
{
    public partial class AdminUsersForm : Form
    {
        public AdminUsersForm()
        {
            InitializeComponent();
            SetupColumns();
            LoadRoles();
            LoadUsers();
        }

        private void SetupColumns()
        {
            listViewUsers.View = View.Details;
            listViewUsers.FullRowSelect = true;
            listViewUsers.Columns.Clear();
            listViewUsers.Columns.Add("ID", 50);
            listViewUsers.Columns.Add("ФИО", 200);
            listViewUsers.Columns.Add("Логин", 150);
            listViewUsers.Columns.Add("Роль", 120);
        }

        private void LoadRoles()
        {
            using (var db = new CleanDB())
            {
                cmbRoles.DataSource = db.Roles.ToList();
                cmbRoles.DisplayMember = "Name";
                cmbRoles.ValueMember = "Id";
            }
        }

        private void LoadUsers()
        {
            listViewUsers.Items.Clear();
            using (var db = new CleanDB())
            {
                // Загружаем всех, кроме текущего админа (чтобы сам себя не удалил)
                var users = db.Users.Include(u => u.Role)
                                   .Where(u => u.Id != CurrentUser.User.Id)
                                   .ToList();

                foreach (var user in users)
                {
                    var item = new ListViewItem(user.Id.ToString());
                    item.SubItems.Add(user.FullName);
                    item.SubItems.Add(user.Role?.Name ?? "Нет роли");
                    item.Tag = user.Id; // Сохраняем ID для удаления
                    listViewUsers.Items.Add(item);
                }
            }
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Заполните логин и пароль!");
                return;
            }

            using (var db = new CleanDB())
            {
                var newUser = new User
                {
                    FullName = txtFullName.Text,
                    Password = txtPassword.Text, // В идеале тут должно быть хеширование
                    RoleId = (int)cmbRoles.SelectedValue
                };

                db.Users.Add(newUser);
                db.SaveChanges();
            }
            LoadUsers();
            ClearInputs();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (listViewUsers.SelectedItems.Count == 0) return;

            var userId = (int)listViewUsers.SelectedItems[0].Tag;
            var confirm = MessageBox.Show("Удалить этого пользователя?", "Подтверждение", MessageBoxButtons.YesNo);

            if (confirm == DialogResult.Yes)
            {
                using (var db = new CleanDB())
                {
                    var user = db.Users.Find(userId);
                    if (user != null)
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                    }
                }
                LoadUsers();
            }
        }

        private void ClearInputs()
        {
            txtFullName.Clear();
            txtLogin.Clear();
            txtPassword.Clear();
        }
    }
}