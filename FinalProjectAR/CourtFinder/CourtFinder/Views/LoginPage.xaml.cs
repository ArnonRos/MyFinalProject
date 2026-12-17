using ViewModels;

namespace Views
{
    public partial class LoginPage : ContentPage
    {
        // ה-ViewModel מוזרק אוטומטית דרך Dependency Injection
        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
