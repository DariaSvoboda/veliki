using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeStore
{
    public enum UserRole
    {
        Guest,
        Client,
        Manager,
        Admin
    }

    public static class AppSession
    {
        public static int UserId { get; private set; }
        public static string FullName { get; private set; } = "Гость";
        public static UserRole Role { get; private set; } = UserRole.Guest;


        public static bool CanUseFilters => Role == UserRole.Manager || Role == UserRole.Admin;
        public static bool CanViewOrders => Role == UserRole.Manager || Role == UserRole.Admin;
        public static bool CanEditData => Role == UserRole.Admin;

        public static void SignIn(int userId, string fullName, UserRole role)
        {
            UserId = userId;
            FullName = fullName;
            Role = role;
        }

        public static void SignOut()
        {
            UserId = 0;
            FullName = "Гость";
            Role = UserRole.Guest;
        }

        public static UserRole ParseRole(string roleName)
        {
            switch ((roleName ?? string.Empty).Trim().ToLower())
            {
                case "администратор":
                    return UserRole.Admin;
                case "менеджер":
                    return UserRole.Manager;
                default:
                    return UserRole.Client;
            }
        }

        public static string RoleTitle()
        {
            switch (Role)
            {
                case UserRole.Admin:
                    return "Администратор";
                case UserRole.Manager:
                    return "Менеджер";
                case UserRole.Client:
                    return "Авторизированный клиент";
                default:
                    return "Гость";
            }
        }
    }
}