using SQLite;

namespace Models
{
    // טבלת משתמשים
    [Table("Users")]
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Unique, NotNull]
        public string Username { get; set; } = string.Empty;

        [NotNull]
        public string Password { get; set; } = string.Empty;

        [NotNull]
        public string Email { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        // תפקיד המשתמש: "Admin" או "Customer" (משתמש רשום).
        // אורח הוא מי שלא התחבר בכלל, ולכן הוא לא נשמר בטבלה.
        [NotNull]
        public string Role { get; set; } = "Customer";

        // משתמש שהמנהל חסם לא יכול להתחבר
        public bool IsBlocked { get; set; }

        [Ignore]
        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}
