namespace Models
{
    public class Court
    {
        public string Name { get; set; } = string.Empty;
        public string Sport { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public int Price { get; set; }

        // האפליקציה שמציעה את המגרש
        public string Source { get; set; } = string.Empty;

        public string PriceText => $"{Price} ₪ לשעה";

        public string Details => $"{Sport} | {City}";
    }
}
