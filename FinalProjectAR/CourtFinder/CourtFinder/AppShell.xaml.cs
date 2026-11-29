using Models;
using Views;

namespace CourtFinder
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // מסכים שלא נמצאים בתפריט
            Routing.RegisterRoute("LoginPage", typeof(LoginPage));
            Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
            Routing.RegisterRoute("CourtDetailsPage", typeof(CourtDetailsPage));
        }

        /// <summary>
        /// התנתקות מתפריט הצד
        /// </summary>
        private async void OnLogoutMenuItemClicked(object sender, EventArgs e)
        {
            AppSession.CurrentUser = null;

            Shell.Current.FlyoutIsPresented = false;
            await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
