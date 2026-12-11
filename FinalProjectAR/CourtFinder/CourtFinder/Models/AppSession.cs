namespace Models
{
    // שומר בזיכרון את המשתמש שמחובר כרגע (לא נשמר במסד הנתונים)
    public static class AppSession
    {
        // null אומר שאין משתמש מחובר, כלומר אורח
        public static User? CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static bool IsGuest => CurrentUser == null;

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
    }
}
