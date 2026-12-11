namespace Models
{
    // מודל לתצוגה בלבד: מחבר נתונים מהטבלה Courts ומהטבלה CourtPrices
    // כדי להציג ברשימה מגרש יחד עם המחיר והאפליקציה שמציעה אותו
    public class CourtPriceDisplay
    {
        public int CourtId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Source { get; set; } = string.Empty;
        public int Price { get; set; }

        public string PriceText => $"{Price} ₪ לשעה";

        public string Details => $"{Sport} | {City}";
    }
}
