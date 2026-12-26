using System.Windows.Input;
using Models;
using Services;

namespace ViewModels
{
    public class UpdateDetailsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _username = string.Empty;
        private string _email = string.Empty;
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _phone = string.Empty;
        private string _currentPassword = string.Empty;
        private string _newPassword = string.Empty;
        private string _confirmNewPassword = string.Empty;
        private string _roleText = string.Empty;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        public string LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public string CurrentPassword
        {
            get => _currentPassword;
            set { _currentPassword = value; OnPropertyChanged(); }
        }

        public string NewPassword
        {
            get => _newPassword;
            set { _newPassword = value; OnPropertyChanged(); }
        }

        public string ConfirmNewPassword
        {
            get => _confirmNewPassword;
            set { _confirmNewPassword = value; OnPropertyChanged(); }
        }

        public string RoleText
        {
            get => _roleText;
            set { _roleText = value; OnPropertyChanged(); }
        }

        public ICommand SaveDetailsCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        public UpdateDetailsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "עדכון פרטים וסיסמה";
            Description = "המשתמש יכול לשנות את הפרטים האישיים שלו ולעדכן סיסמה.";

            SaveDetailsCommand = new Command(async () => await SaveDetailsAsync());
            ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        }

        // מציג את הפרטים של המשתמש המחובר
        public void Load()
        {
            var user = AppSession.CurrentUser;
            if (user == null)
                return;

            Username = user.Username;
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
            Phone = user.Phone;
            RoleText = AppSession.IsAdmin ? "סוג משתמש: מנהל" : "סוג משתמש: משתמש רשום";

            ClearPasswords();
        }

        private void ClearPasswords()
        {
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmNewPassword = string.Empty;
        }

        private async Task SaveDetailsAsync()
        {
            var currentUser = AppSession.CurrentUser;
            if (currentUser == null)
                return;

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email))
            {
                await ShowAlertAsync("שגיאה", "חובה למלא שם משתמש ואימייל", "אישור");
                return;
            }

            if (!Email.Contains('@'))
            {
                await ShowAlertAsync("שגיאה", "כתובת האימייל אינה תקינה", "אישור");
                return;
            }

            var user = new User
            {
                Id = currentUser.Id,
                Username = Username.Trim(),
                Email = Email.Trim(),
                FirstName = FirstName.Trim(),
                LastName = LastName.Trim(),
                Phone = Phone.Trim()
            };

            try
            {
                bool isSuccess = await _databaseService.UpdateUserDetailsAsync(user);

                if (isSuccess)
                {
                    // מעדכנים גם את המשתמש ששמור בזיכרון
                    currentUser.Username = user.Username;
                    currentUser.Email = user.Email;
                    currentUser.FirstName = user.FirstName;
                    currentUser.LastName = user.LastName;
                    currentUser.Phone = user.Phone;

                    await ShowAlertAsync("הצלחה", "הפרטים נשמרו", "אישור");
                }
                else
                {
                    await ShowAlertAsync("שגיאה", "שם המשתמש כבר תפוס", "אישור");
                }
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "אירעה שגיאה בשמירת הפרטים", "אישור");
            }
        }

        private async Task ChangePasswordAsync()
        {
            var currentUser = AppSession.CurrentUser;
            if (currentUser == null)
                return;

            if (NewPassword.Length < 3)
            {
                await ShowAlertAsync("שגיאה", "הסיסמה קצרה מדי (לפחות 3 תווים)", "אישור");
                return;
            }

            if (NewPassword != ConfirmNewPassword)
            {
                await ShowAlertAsync("שגיאה", "הסיסמאות אינן זהות", "אישור");
                return;
            }

            try
            {
                bool isSuccess = await _databaseService.ChangePasswordAsync(currentUser.Id, CurrentPassword, NewPassword);

                if (isSuccess)
                {
                    currentUser.Password = NewPassword;
                    ClearPasswords();
                    await ShowAlertAsync("הצלחה", "הסיסמה עודכנה", "אישור");
                }
                else
                {
                    await ShowAlertAsync("שגיאה", "הסיסמה הנוכחית שגויה", "אישור");
                }
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "אירעה שגיאה בעדכון הסיסמה", "אישור");
            }
        }
    }
}
