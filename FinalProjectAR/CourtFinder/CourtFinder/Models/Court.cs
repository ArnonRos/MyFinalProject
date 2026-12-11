using SQLite;

namespace Models
{
    // טבלת מגרשים. כל מגרש מופיע פעם אחת, והמחירים שלו נמצאים בטבלה CourtPrices
    [Table("Courts")]
    public class Court
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [NotNull]
        public string Name { get; set; } = string.Empty;

        [Indexed, NotNull]
        public string Sport { get; set; } = string.Empty;

        [Indexed, NotNull]
        public string City { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string SurfaceType { get; set; } = string.Empty;

        public string OpeningHours { get; set; } = string.Empty;
    }
}
