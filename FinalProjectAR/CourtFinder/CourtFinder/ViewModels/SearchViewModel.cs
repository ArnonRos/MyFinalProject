using System.Windows.Input;

namespace ViewModels
{
    public class SearchViewModel : BaseViewModel
    {
        private string? _selectedSport;
        private string _location = string.Empty;

        public List<string> Sports { get; } = new() { "כדורגל", "כדורסל", "טניס", "פאדל" };

        public string? SelectedSport
        {
            get => _selectedSport;
            set
            {
                if (_selectedSport != value)
                {
                    _selectedSport = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Location
        {
            get => _location;
            set
            {
                if (_location != value)
                {
                    _location = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SearchCommand { get; }

        public SearchViewModel()
        {
            Title = "חיפוש מגרש";
            Description = "המסך הראשי. המשתמש בוחר ספורט, מיקום, תאריך ושעה, והאפליקציה מחפשת מגרשים מתאימים.";

            SearchCommand = new Command(async () => await Shell.Current.GoToAsync("//ResultsPage"));
        }
    }
}
