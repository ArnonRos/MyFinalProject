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

        // בודק האם למשתמש הנוכחי מותר לפתוח מסך מסוים
        public static bool CanOpenPage(string route)
        {
            // מסך הניהול פתוח רק למנהל
            if (route.Contains("AdminPage"))
                return IsAdmin;

            // מסכים אישיים פתוחים רק למי שהתחבר
            if (route.Contains("FavoritesPage") || route.Contains("UpdateDetailsPage"))
                return IsLoggedIn;

            // כל שאר המסכים פתוחים לכולם, גם לאורח
            return true;
        }
    }
}
