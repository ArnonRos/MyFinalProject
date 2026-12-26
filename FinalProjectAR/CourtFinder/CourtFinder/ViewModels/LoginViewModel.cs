using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _password = string.Empty;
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

        public ICommand LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        // קבלת השירות דרך הבנאי (Dependency Injection)
        public LoginViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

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
            if (IsLoading) return;

            IsLoading = true;
            ErrorMessage = string.Empty;

            try
            {
                var result = await _databaseService.ValidateUserAsync(Username.Trim(), Password);

                if (result.IsSuccess)
                {
                    // התחברות תקינה: שומרים את המשתמש ועוברים למסך הראשי
                    var user = result.AuthenticatedUser!;
                    AppSession.CurrentUser = user;
                    Password = string.Empty;

                    await ShowAlertAsync("ברוך הבא", $"שלום {user.Username}!", "אישור");
                    await Shell.Current.GoToAsync("//SearchPage");
                }
                else
                {
                    // שם או סיסמה שגויים, או משתמש חסום
                    ErrorMessage = result.ErrorMessage;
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
