using Models;

namespace ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        public List<CourtPriceDisplay> Courts { get; } = SampleData.GetCourtPriceDisplays().Take(2).ToList();

        public FavoritesViewModel()
        {
            Title = "המועדפים שלי";
            Description = "רשימת המגרשים ששמרתי כדי לחזור אליהם בקלות.";
        }
    }
}
