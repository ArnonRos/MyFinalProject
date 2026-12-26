using ViewModels;

namespace Views
{
    public partial class AdminPage : ContentPage
    {
        private readonly AdminViewModel _viewModel;

        public AdminPage(AdminViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            BindingContext = viewModel;
        }

        // טוען את המשתמשים מהמסד בכל פעם שהמסך מוצג
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadAsync();
        }
    }
}
