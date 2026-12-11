using SQLite;

namespace Models
{
    // טבלת מחירים. לאותו מגרש יכולים להיות כמה מחירים, אחד בכל אפליקציית הזמנות
    [Table("CourtPrices")]
    public class CourtPrice
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // מפתח זר למגרש
        [Indexed, NotNull]
        public int CourtId { get; set; }

        // שם האפליקציה שמציעה את המחיר (GoPlay, LAZUZ ...)
        [NotNull]
        public string Source { get; set; } = string.Empty;

        [NotNull]
        public int PricePerHour { get; set; }

        public string BookingUrl { get; set; } = string.Empty;

        [Ignore]
        public string PriceText => $"{PricePerHour} ₪ לשעה";
    }
}
