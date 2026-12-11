using SQLite;

namespace Models
{
    // טבלת מועדפים. כל שורה אומרת שמשתמש מסוים שמר מגרש מסוים
    [Table("Favorites")]
    public class Favorite
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // מפתח זר למשתמש
        [Indexed, NotNull]
        public int UserId { get; set; }

        // מפתח זר למגרש
        [Indexed, NotNull]
        public int CourtId { get; set; }
    }
}
