using System;
using cleandb1.Models; // Проверьте, что этот using есть!

namespace cleandb1
{
    public static class CurrentUser
    {
        // Свойство должно быть public и называться User
        public static User User { get; set; }

        public static bool IsAdmin => User?.RoleId == 3;
        public static bool IsManager => User?.RoleId == 2 || IsAdmin;
        public static bool IsClient => User?.RoleId == 1;

        public static void Logout()
        {
            User = null;
        }
    }
}