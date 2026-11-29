namespace Models
{
    // נתוני דוגמה לשלב הסטטי. בהמשך יוחלפו בנתונים מהשרת.
    public static class SampleData
    {
        public static List<Court> GetCourts()
        {
            return new List<Court>
            {
                new Court { Name = "מגרש כדורגל קטן", Sport = "כדורגל", City = "רעננה", Price = 220, Source = "GoPlay" },
                new Court { Name = "מגרש כדורגל סינתטי", Sport = "כדורגל", City = "כפר סבא", Price = 200, Source = "LAZUZ" },
                new Court { Name = "מגרש כדורסל פתוח", Sport = "כדורסל", City = "הוד השרון", Price = 120, Source = "Matchpointer" },
                new Court { Name = "מגרש פאדל", Sport = "פאדל", City = "הרצליה", Price = 160, Source = "GoPlay" }
            };
        }
    }
}
