namespace Models
{
    // נתונים מחושבים למסך הניהול (לא נשמרים בטבלה)
    public class AdminStats
    {
        public int TotalUsers { get; set; }
        public int TotalCourts { get; set; }
        public int TotalPrices { get; set; }
        public double AveragePrice { get; set; }
    }
}
