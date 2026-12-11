namespace Models
{
    public enum CourtSortOption
    {
        CheapestFirst,
        MostExpensiveFirst,
        ByName,
        ByCity
    }

    // מחבר בין הערך בקוד לבין הטקסט שמוצג למשתמש ב-Picker
    public class CourtSortOptionItem
    {
        public CourtSortOption Option { get; set; }
        public string DisplayName { get; set; } = string.Empty;
    }
}
