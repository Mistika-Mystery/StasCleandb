using System;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using cleandb1.Models;

namespace cleandb1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, введите логин и пароль", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (CleanDB db = new CleanDB())
                {
                    // Ищем пользователя и ОБЯЗАТЕЛЬНО подгружаем Роль через .Include
                    var user = db.Users
                        .Include(u => u.Role)
                        .FirstOrDefault(u => (u.Email == login || u.Phone == login) && u.Password == password);

                    if (user != null)
                    {
                        // --- ШАГ ЗАПОМИНАНИЯ ---
                        // Сохраняем найденного пользователя в наш статический класс
                        CurrentUser.User = user;

                        MessageBox.Show($"Добро пожаловать, {user.FullName}!\nВаша роль: {user.Role.Name}",
                            "Авторизация успешна", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // --- ПЕРЕХОД НА ГЛАВНУЮ ФОРМУ ---
                        // Создаем экземпляр главного окна (убедись, что файл ProductCatalogWindow.cs создан)
                        ProductCatalogWindow catalog = new ProductCatalogWindow();

                        this.Hide(); // Скрываем окно логина
                        catalog.ShowDialog(); // Открываем каталог

                        // После закрытия каталога закрываем и всё приложение
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при подключении к БД: {ex.Message}", "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblToRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegistrationForm regForm = new RegistrationForm();
            this.Hide();
            regForm.ShowDialog();
            this.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtLogin.Clear();
            txtPassword.Clear();
        }

        // Пустой метод, если он привязан в дизайнере
        private void lblLogo_Click(object sender, EventArgs e) { }
    }
}