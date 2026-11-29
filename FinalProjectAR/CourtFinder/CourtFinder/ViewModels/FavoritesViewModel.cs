using Models;

namespace ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        public List<Court> Courts { get; } = SampleData.GetCourts().Take(2).ToList();

        public FavoritesViewModel()
        {
            Title = "המועדפים שלי";
            Description = "רשימת המגרשים ששמרתי כדי לחזור אליהם בקלות.";
        }
    }
}
