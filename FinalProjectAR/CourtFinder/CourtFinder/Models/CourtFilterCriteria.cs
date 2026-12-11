namespace Models
{
    // כל הקריטריונים של החיפוש במקום אחד
    public class CourtFilterCriteria
    {
        public string Sport { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Today;
        public TimeSpan Time { get; set; }
        public int? MaxPrice { get; set; }
        public CourtSortOption SortBy { get; set; } = CourtSortOption.CheapestFirst;
    }
}
