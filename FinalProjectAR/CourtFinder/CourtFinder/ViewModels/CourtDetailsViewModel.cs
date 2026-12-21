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
        private List<CourtPrice> _prices = new();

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

        public List<CourtPrice> Prices
        {
            get => _prices;
            set { _prices = value; OnPropertyChanged(); }
        }

        public ICommand AddToFavoritesCommand { get; }
        public ICommand OpenBookingSiteCommand { get; }

        public CourtDetailsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "פרטי מגרש";
            Description = "מציג את כל המידע על מגרש אחד: כתובת, סוג משטח, מחירים ושעות פעילות.";

            AddToFavoritesCommand = new Command(async () => await ShowAlertAsync("הודעה", "המגרש יתווסף למועדפים בשלב הבא של הפרויקט", "אישור"));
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

                Prices = await _databaseService.GetPricesByCourtAsync(courtId);

                var cheapest = Prices.MinBy(p => p.PricePerHour);
                PriceText = cheapest == null
                    ? "אין מחירים זמינים"
                    : $"המחיר הנמוך ביותר: {cheapest.PriceText} ({cheapest.Source})";
            }
            catch (Exception)
            {
                Name = "אירעה שגיאה בטעינת המגרש";
            }
        }
    }
}
