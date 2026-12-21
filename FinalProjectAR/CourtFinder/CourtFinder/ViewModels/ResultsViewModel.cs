using Models;
using Services;

namespace ViewModels
{
    public class ResultsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private List<CourtPriceDisplay> _courts = new();
        private string _cheapestText = string.Empty;
        private CourtPriceDisplay? _selectedCourt;

        public List<CourtPriceDisplay> Courts
        {
            get => _courts;
            set
            {
                _courts = value;
                OnPropertyChanged();
            }
        }

        public string CheapestText
        {
            get => _cheapestText;
            set
            {
                _cheapestText = value;
                OnPropertyChanged();
            }
        }

        // המגרש שהמשתמש לחץ עליו ברשימה. ברגע שנבחר פותחים את מסך הפרטים
        public CourtPriceDisplay? SelectedCourt
        {
            get => _selectedCourt;
            set
            {
                _selectedCourt = value;
                OnPropertyChanged();

                if (value != null)
                {
                    _ = OpenDetailsAsync(value.CourtId);
                }
            }
        }

        public ResultsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "תוצאות חיפוש";
            Description = "מציג את המגרשים שנמצאו באזור, עם המחיר והאפליקציה שמציעה אותו, כדי להשוות ביניהם.";
        }

        private async Task OpenDetailsAsync(int courtId)
        {
            await Shell.Current.GoToAsync($"CourtDetailsPage?courtId={courtId}");

            // מאפסים את הבחירה כדי שאפשר יהיה ללחוץ שוב על אותו מגרש
            SelectedCourt = null;
        }

        public async Task LoadAsync()
        {
            try
            {
                Courts = await _databaseService.GetCourtPriceDisplaysAsync();

                var cheapest = Courts.MinBy(c => c.Price);
                CheapestText = cheapest == null
                    ? "לא נמצאו מגרשים"
                    : $"הכי משתלם: {cheapest.Name} ({cheapest.PriceText}, {cheapest.Source})";
            }
            catch (Exception)
            {
                CheapestText = "אירעה שגיאה בטעינת המגרשים";
            }
        }
    }
}
