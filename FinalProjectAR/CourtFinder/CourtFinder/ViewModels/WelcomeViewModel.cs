using System.Windows.Input;
using Models;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        public ICommand NavigateToLoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }
        public ICommand ContinueAsGuestCommand { get; }

        public WelcomeViewModel()
        {
            Title = "ברוכים הבאים";
            Description = "מסך הפתיחה של האפליקציה. מכאן המשתמש בוחר להתחבר, להירשם או להמשיך כאורח.";

            NavigateToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("LoginPage"));
            NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
            ContinueAsGuestCommand = new Command(async () => await ContinueAsGuestAsync());
        }

        private async Task ContinueAsGuestAsync()
        {
            // אורח = אין משתמש מחובר
            AppSession.CurrentUser = null;
            await Shell.Current.GoToAsync("//SearchPage");
        }
    }
}
