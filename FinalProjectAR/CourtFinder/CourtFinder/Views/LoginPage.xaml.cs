using ViewModels;

namespace Views
{
    public partial class LoginPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public LoginPage() : this(new LoginViewModel())
        {
        }

        public LoginPage(LoginViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
