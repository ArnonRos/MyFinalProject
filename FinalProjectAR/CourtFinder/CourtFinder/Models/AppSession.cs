namespace Models
{
    // שומר את המשתמש שמחובר כרגע
    public static class AppSession
    {
        public static User? CurrentUser { get; set; }

        public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";
    }
}
