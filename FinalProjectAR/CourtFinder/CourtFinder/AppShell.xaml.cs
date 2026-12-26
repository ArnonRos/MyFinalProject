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

            UpdateMenu();
        }

        // נקרא לפני כל מעבר בין מסכים. אם אין הרשאה למסך, המעבר מתבטל
        protected override async void OnNavigating(ShellNavigatingEventArgs args)
        {
            base.OnNavigating(args);

            if (args.CanCancel && !AppSession.CanOpenPage(args.Target.Location.OriginalString))
            {
                args.Cancel();
                await DisplayAlertAsync("אין הרשאה", "אין לך הרשאה לפתוח את המסך הזה", "אישור");
            }
        }

        // אחרי כל מעבר מעדכנים את התפריט לפי המשתמש המחובר
        protected override void OnNavigated(ShellNavigatedEventArgs args)
        {
            base.OnNavigated(args);
            UpdateMenu();
        }

        private void UpdateMenu()
        {
            // בזמן טעינת ה-XAML הפריטים עדיין לא קיימים
            if (logoutItem == null)
                return;

            favoritesItem.FlyoutItemIsVisible = AppSession.IsLoggedIn;
            detailsItem.FlyoutItemIsVisible = AppSession.IsLoggedIn;
            adminItem.FlyoutItemIsVisible = AppSession.IsAdmin;

            logoutItem.Text = AppSession.IsGuest ? "התחברות / הרשמה" : "התנתק מהחשבון";
        }

        /// <summary>
        /// התנתקות מתפריט הצד (אורח חוזר כך למסך הפתיחה כדי להתחבר)
        /// </summary>
        private async void OnLogoutMenuItemClicked(object sender, EventArgs e)
        {
            AppSession.CurrentUser = null;

            Shell.Current.FlyoutIsPresented = false;
            await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
