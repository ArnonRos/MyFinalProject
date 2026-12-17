using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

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

        // הודעת שגיאה שמוצגת במסך
        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                if (_errorMessage != value)
                {
                    _errorMessage = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasError));
                }
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

        public ICommand RegisterCommand { get; }

        public RegisterViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "הרשמה";
            Description = "מסך הרשמה למשתמש חדש. המשתמש בוחר שם משתמש, מזין אימייל וסיסמה ויוצר חשבון.";

            RegisterCommand = new Command(async () => await RegisterAsync(), CanRegister);
        }

        private bool CanRegister()
        {
            // הכפתור פעיל רק כשכל שדות החובה מלאים והסיסמאות זהות
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   IsPasswordMatch;
        }

        private async Task RegisterAsync()
        {
            if (IsLoading) return;

            ErrorMessage = string.Empty;

            // בדיקות תקינות קלט בסיסיות
            if (!Email.Contains('@'))
            {
                ErrorMessage = "כתובת האימייל אינה תקינה";
                return;
            }

            if (Password.Length < 3)
            {
                ErrorMessage = "הסיסמה קצרה מדי (לפחות 3 תווים)";
                return;
            }

            IsLoading = true;

            try
            {
                // בדיקה שהמשתמש עדיין לא קיים
                bool exists = await _databaseService.DoesUserExistAsync(Username.Trim());
                if (exists)
                {
                    ErrorMessage = "שם המשתמש כבר קיים במערכת";
                    return;
                }

                var newUser = new User
                {
                    Username = Username.Trim(),
                    Email = Email.Trim(),
                    Password = Password
                };

                bool isSuccess = await _databaseService.RegisterUserAsync(newUser);

                if (isSuccess)
                {
                    await ShowAlertAsync("הצלחה", "החשבון נוצר בהצלחה! כעת ניתן להתחבר", "אישור");
                    await Shell.Current.GoToAsync("LoginPage");
                }
                else
                {
                    ErrorMessage = "ההרשמה נכשלה, נסה שוב";
                }
            }
            catch (Exception)
            {
                ErrorMessage = "אירעה שגיאה בגישה למסד הנתונים, נסה שוב";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}
