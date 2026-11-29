using System.Windows.Input;

namespace ViewModels
{
    public class WelcomeViewModel : BaseViewModel
    {
        public ICommand NavigateToLoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public WelcomeViewModel()
        {
            Title = "ברוכים הבאים";
            Description = "מסך הפתיחה של האפליקציה. מכאן המשתמש בוחר להתחבר או להירשם.";

            NavigateToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("LoginPage"));
            NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
        }
    }
}
