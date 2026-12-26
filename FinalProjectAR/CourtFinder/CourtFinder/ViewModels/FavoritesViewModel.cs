using System.Collections.ObjectModel;
using Models;
using Services;

namespace ViewModels
{
    public class FavoritesViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<CourtPriceDisplay> Courts { get; } = new();

        public FavoritesViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "המועדפים שלי";
            Description = "רשימת המגרשים ששמרתי כדי לחזור אליהם בקלות.";
        }

        public async Task LoadAsync()
        {
            var user = AppSession.CurrentUser;
            Courts.Clear();

            if (user == null)
                return;

            try
            {
                var favorites = await _databaseService.GetFavoriteCourtsAsync(user.Id);
                var prices = await _databaseService.GetCourtPriceDisplaysAsync();

                foreach (var court in favorites)
                {
                    // המחירים ממוינים מהזול ליקר, אז הראשון שנמצא הוא הזול ביותר
                    var cheapest = prices.FirstOrDefault(p => p.CourtId == court.Id);
                    if (cheapest != null)
                        Courts.Add(cheapest);
                }
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "לא ניתן לטעון את המועדפים", "אישור");
            }
        }
    }
}
