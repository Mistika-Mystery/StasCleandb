using System;
using System.Linq;
using System.Windows.Forms;
using cleandb1.Models; // Убедитесь, что пространство имен совпадает с вашим проектом

namespace cleandb1
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
        }

        // Этот метод ОБЯЗАТЕЛЬНО должен называться именно так, как в дизайнере
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string pass = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Заполните обязательные поля!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (CleanDB db = new CleanDB())
                {
                    // Проверка на дубликат Email
                    if (db.Users.Any(u => u.Email == email))
                    {
                        MessageBox.Show("Пользователь с таким Email уже существует!");
                        return;
                    }

                    // Создание нового пользователя (ООП в действии)
                    User newUser = new User
                    {
                        FullName = name,
                        Email = email,
                        Phone = phone,
                        Password = pass,
                        RoleId = 3 // Роль "Клиент"
                    };

                    db.Users.Add(newUser);
                    db.SaveChanges(); // Сохранение в SQL Server

                    MessageBox.Show("Регистрация завершена успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Метод для ссылки "Назад"
        private void lblBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }
      
    }
}