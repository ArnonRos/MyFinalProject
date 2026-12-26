using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    // IQueryAttributable מאפשר לקבל פרמטרים מהניווט (כאן: ה-Id של המגרש)
    public class CourtDetailsViewModel : BaseViewModel, IQueryAttributable
    {
        private readonly IDatabaseService _databaseService;

        private string _name = string.Empty;
        private string _address = string.Empty;
        private string _surface = string.Empty;
        private string _priceText = string.Empty;
        private string _hours = string.Empty;
        private int _courtId;
        private bool _isFavorite;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        public string Surface
        {
            get => _surface;
            set { _surface = value; OnPropertyChanged(); }
        }

        public string PriceText
        {
            get => _priceText;
            set { _priceText = value; OnPropertyChanged(); }
        }

        public string Hours
        {
            get => _hours;
            set { _hours = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CourtPrice> Prices { get; } = new();

        public bool IsLoggedIn => AppSession.IsLoggedIn;
        public bool IsGuest => AppSession.IsGuest;

        public string FavoriteButtonText => _isFavorite ? "הסר מהמועדפים" : "הוסף למועדפים";

        public ICommand ToggleFavoriteCommand { get; }
        public ICommand OpenBookingSiteCommand { get; }

        public CourtDetailsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "פרטי מגרש";
            Description = "מציג את כל המידע על מגרש אחד: כתובת, סוג משטח, מחירים ושעות פעילות.";

            ToggleFavoriteCommand = new Command(async () => await ToggleFavoriteAsync());
            OpenBookingSiteCommand = new Command(async () => await ShowAlertAsync("הודעה", "כאן יהיה מעבר לאתר ההזמנה בשלב הבא של הפרויקט", "אישור"));
        }

        // נקרא אוטומטית כשמנווטים עם ?courtId=...
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("courtId", out var value) && int.TryParse(value?.ToString(), out int courtId))
            {
                _ = LoadCourtAsync(courtId);
            }
        }

        private async Task LoadCourtAsync(int courtId)
        {
            try
            {
                var court = await _databaseService.GetCourtByIdAsync(courtId);
                if (court == null)
                {
                    Name = "המגרש לא נמצא";
                    return;
                }

                Name = court.Name;
                Address = $"כתובת: {court.Address}, {court.City}";
                Surface = $"סוג משטח: {court.SurfaceType}";
                Hours = $"שעות פעילות: {court.OpeningHours}";

                var prices = await _databaseService.GetPricesByCourtAsync(courtId);

                Prices.Clear();
                foreach (var price in prices)
                {
                    Prices.Add(price);
                }

                var cheapest = prices.MinBy(p => p.PricePerHour);
                PriceText = cheapest == null
                    ? "אין מחירים זמינים"
                    : $"המחיר הנמוך ביותר: {cheapest.PriceText} ({cheapest.Source})";

                _courtId = courtId;
                await RefreshFavoriteAsync();
            }
            catch (Exception)
            {
                Name = "אירעה שגיאה בטעינת המגרש";
            }
        }

        // בודק אם המגרש כבר במועדפים של המשתמש ומעדכן את הכפתור
        public async Task RefreshFavoriteAsync()
        {
            OnPropertyChanged(nameof(IsLoggedIn));
            OnPropertyChanged(nameof(IsGuest));

            var user = AppSession.CurrentUser;
            _isFavorite = false;

            if (user != null && _courtId != 0)
            {
                try
                {
                    var favorites = await _databaseService.GetFavoriteCourtsAsync(user.Id);
                    _isFavorite = favorites.Any(c => c.Id == _courtId);
                }
                catch (Exception)
                {
                    // אם הבדיקה נכשלה, הכפתור נשאר על "הוסף למועדפים"
                }
            }

            OnPropertyChanged(nameof(FavoriteButtonText));
        }

        private async Task ToggleFavoriteAsync()
        {
            var user = AppSession.CurrentUser;
            if (user == null || _courtId == 0)
                return;

            try
            {
                if (_isFavorite)
                    await _databaseService.RemoveFavoriteAsync(user.Id, _courtId);
                else
                    await _databaseService.AddFavoriteAsync(user.Id, _courtId);

                await RefreshFavoriteAsync();
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "לא ניתן לעדכן את המועדפים", "אישור");
            }
        }
    }
}
