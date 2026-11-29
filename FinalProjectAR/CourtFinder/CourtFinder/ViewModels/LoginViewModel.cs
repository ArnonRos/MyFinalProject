using System.Windows.Input;
using Models;

namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public LoginViewModel()
        {
            Title = "התחברות";
            Description = "מסך התחברות למשתמש קיים. המשתמש מזין שם משתמש וסיסמה ונכנס לאפליקציה.";

            LoginCommand = new Command(async () => await OnLoginAsync(), CanLogin);
            NavigateToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("RegisterPage"));
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
        }

        private async Task OnLoginAsync()
        {
            // בשלב הסטטי אין בדיקה מול מסד נתונים, רק מעבר למסך הראשי
            AppSession.CurrentUser = new User { Username = Username.Trim() };

            await ShowAlertAsync("ברוך הבא", $"שלום {Username.Trim()}!", "אישור");
            await Shell.Current.GoToAsync("//SearchPage");
        }
    }
}
