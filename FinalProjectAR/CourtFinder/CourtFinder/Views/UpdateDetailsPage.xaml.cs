using ViewModels;

namespace Views
{
    public partial class UpdateDetailsPage : ContentPage
    {
        private readonly UpdateDetailsViewModel _viewModel;

        public UpdateDetailsPage(UpdateDetailsViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        // ממלא את השדות בפרטים של המשתמש המחובר בכל פעם שהמסך מוצג
        protected override void OnAppearing()
        {
            base.OnAppearing();
            _viewModel.Load();
        }
    }
}
