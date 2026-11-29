using System.Windows.Input;

namespace ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    ((Command)RegisterCommand).ChangeCanExecute();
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
                    OnPropertyChanged(nameof(IsPasswordMatch));
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set
            {
                if (_confirmPassword != value)
                {
                    _confirmPassword = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPasswordMatch));
                    ((Command)RegisterCommand).ChangeCanExecute();
                }
            }
        }

        public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

        public ICommand RegisterCommand { get; }

        public RegisterViewModel()
        {
            Title = "הרשמה";
            Description = "מסך הרשמה למשתמש חדש. המשתמש בוחר שם משתמש, מזין אימייל וסיסמה ויוצר חשבון.";

            RegisterCommand = new Command(async () => await RegisterAsync(), CanRegister);
        }

        private bool CanRegister()
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   IsPasswordMatch;
        }

        private async Task RegisterAsync()
        {
            // בשלב הסטטי לא שומרים את המשתמש, רק עוברים למסך ההתחברות
            await ShowAlertAsync("הצלחה", "החשבון נוצר בהצלחה! כעת ניתן להתחבר", "אישור");
            await Shell.Current.GoToAsync("LoginPage");
        }
    }
}
