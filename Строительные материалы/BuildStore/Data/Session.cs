namespace BuildStore
{
    public class User
    {
        public int UserId { get; set; }
        public string RoleName { get; set; }
        public string FullName { get; set; }
    }

    public static class Session
    {
        public const string AdminRole = "Администратор";
        public const string ManagerRole = "Менеджер";
        public const string ClientRole = "Авторизированный клиент";
        public const string GuestRole = "Гость";

        public static User CurrentUser { get; private set; }

        public static bool IsLoggedIn { get { return CurrentUser != null; } }
        public static string FullName { get { return CurrentUser == null ? "" : CurrentUser.FullName; } }
        public static bool IsAdmin { get { return CurrentUser != null && CurrentUser.RoleName == AdminRole; } }
        public static bool IsManager { get { return CurrentUser != null && CurrentUser.RoleName == ManagerRole; } }

        /// <summary>Поиск, сортировка и фильтрация доступны менеджеру и администратору.</summary>
        public static bool CanSearch { get { return IsAdmin || IsManager; } }

        public static void SignIn(User user)
        {
            CurrentUser = user;
        }

        public static void SignInAsGuest()
        {
            CurrentUser = new User { UserId = 0, RoleName = GuestRole, FullName = "Гость" };
        }

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
