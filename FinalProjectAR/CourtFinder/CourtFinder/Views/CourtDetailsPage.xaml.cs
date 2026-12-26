using ViewModels;

namespace Views
{
    public partial class CourtDetailsPage : ContentPage
    {
        private readonly CourtDetailsViewModel _viewModel;

        public CourtDetailsPage(CourtDetailsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        // ייתכן שהמשתמש המחובר השתנה, ולכן בודקים מחדש את כפתור המועדפים
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.RefreshFavoriteAsync();
        }
    }
}
