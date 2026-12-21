using ViewModels;

namespace Views
{
    public partial class ResultsPage : ContentPage
    {
        private readonly ResultsViewModel _viewModel;

        public ResultsPage(ResultsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        // טוען את המגרשים מהמסד בכל פעם שהמסך מוצג
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadAsync();
        }
    }
}
