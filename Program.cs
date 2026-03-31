using System;
using System.Windows.Forms;

namespace cleandb1
{
    internal static class Program
    {
        /// <summary>
        ///  Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        
        static void Main()
        {
            // Вместо ApplicationConfiguration.Initialize() используем эти три строки:
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Убедись, что здесь указано имя ТВОЕГО окна
            Application.Run(new LoginForm());
        }
    }
}