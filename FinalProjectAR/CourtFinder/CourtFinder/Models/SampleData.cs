namespace Models
{
    // נתוני דוגמה לשלב הסטטי. בהמשך יוחלפו בנתונים מהמסד
    public static class SampleData
    {
        public static List<Court> GetCourts()
        {
            return new List<Court>
            {
                new Court { Id = 1, Name = "מגרש כדורגל קטן", Sport = "כדורגל", City = "רעננה", Address = "רחוב הדוגמה 5", SurfaceType = "דשא סינתטי", OpeningHours = "08:00 - 23:00" },
                new Court { Id = 2, Name = "מגרש כדורגל סינתטי", Sport = "כדורגל", City = "כפר סבא", Address = "רחוב הספורט 12", SurfaceType = "דשא סינתטי", OpeningHours = "08:00 - 23:00" },
                new Court { Id = 3, Name = "מגרש כדורסל פתוח", Sport = "כדורסל", City = "הוד השרון", Address = "שדרות הנוער 3", SurfaceType = "אספלט", OpeningHours = "07:00 - 22:00" },
                new Court { Id = 4, Name = "מגרש פאדל", Sport = "פאדל", City = "הרצליה", Address = "רחוב המשחק 8", SurfaceType = "דשא סינתטי", OpeningHours = "09:00 - 23:00" }
            };
        }

        public static List<CourtPrice> GetPrices()
        {
            return new List<CourtPrice>
            {
                new CourtPrice { Id = 1, CourtId = 1, Source = "GoPlay", PricePerHour = 220 },
                new CourtPrice { Id = 2, CourtId = 1, Source = "LAZUZ", PricePerHour = 240 },
                new CourtPrice { Id = 3, CourtId = 2, Source = "LAZUZ", PricePerHour = 200 },
                new CourtPrice { Id = 4, CourtId = 3, Source = "Matchpointer", PricePerHour = 120 },
                new CourtPrice { Id = 5, CourtId = 4, Source = "GoPlay", PricePerHour = 160 },
                new CourtPrice { Id = 6, CourtId = 4, Source = "Matchpointer", PricePerHour = 175 }
            };
        }

        // מחבר את המגרשים עם המחירים שלהם, מהזול ליקר
        public static List<CourtPriceDisplay> GetCourtPriceDisplays()
        {
            var courts = GetCourts();
            var result = new List<CourtPriceDisplay>();

            foreach (var price in GetPrices())
            {
                var court = courts.First(c => c.Id == price.CourtId);

                result.Add(new CourtPriceDisplay
                {
                    CourtId = court.Id,
                    Name = court.Name,
                    Sport = court.Sport,
                    City = court.City,
                    Source = price.Source,
                    Price = price.PricePerHour
                });
            }

            return result.OrderBy(r => r.Price).ToList();
        }
    }
}
