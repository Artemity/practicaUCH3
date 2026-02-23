using OOO_Posuda.DB;

namespace OOO_Posuda.Helpers
{
    public static class Session
    {
        private static User? _currentUser;

        public static User? CurrentUser
        {
            get => _currentUser;
            set => _currentUser = value;
        }

        // Используем правильное название навигационного свойства
        public static bool IsAdmin => CurrentUser?.UserRoleNavigation?.RoleName == "Администратор";
        public static bool IsManager => CurrentUser?.UserRoleNavigation?.RoleName == "Менеджер";
        public static bool IsClient => CurrentUser?.UserRoleNavigation?.RoleName == "Клиент";

        public static string UserFullName => CurrentUser != null
            ? $"{CurrentUser.UserSurname} {CurrentUser.UserName} {CurrentUser.UserPatronymic}"
            : "Гость";

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}