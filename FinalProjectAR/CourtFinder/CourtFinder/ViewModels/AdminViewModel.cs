using System.Collections.ObjectModel;
using Services;

namespace ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        private string _usersCountText = string.Empty;
        private string _courtsCountText = string.Empty;

        // כשמוסיפים או מוחקים מהאוסף, הרשימה במסך מתעדכנת לבד
        public ObservableCollection<UserItemViewModel> Users { get; } = new();

        public string UsersCountText
        {
            get => _usersCountText;
            set { _usersCountText = value; OnPropertyChanged(); }
        }

        public string CourtsCountText
        {
            get => _courtsCountText;
            set { _courtsCountText = value; OnPropertyChanged(); }
        }

        public AdminViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            Title = "ניהול";
            Description = "מסך למנהל המערכת. מציג נתונים כלליים ומאפשר לנהל את המשתמשים: חסימה, מחיקה והרשאת מנהל.";
        }

        public async Task LoadAsync()
        {
            IsLoading = true;

            try
            {
                var users = await _databaseService.GetAllUsersAsync();

                Users.Clear();
                foreach (var user in users)
                {
                    // לכל משתמש יוצרים ViewModel משלו עם הכפתורים שלו
                    Users.Add(new UserItemViewModel(user, this));
                }

                await LoadStatsAsync();
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "לא ניתן לטעון את רשימת המשתמשים", "אישור");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadStatsAsync()
        {
            var stats = await _databaseService.GetAdminStatsAsync();

            UsersCountText = $"מספר משתמשים: {stats.TotalUsers}";
            CourtsCountText = $"מספר מגרשים במערכת: {stats.TotalCourts}";
        }

        public async Task ToggleBlockAsync(UserItemViewModel item)
        {
            try
            {
                await _databaseService.SetUserBlockedAsync(item.User, !item.User.IsBlocked);
                item.Refresh();
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "הפעולה נכשלה", "אישור");
            }
        }

        public async Task ToggleAdminAsync(UserItemViewModel item)
        {
            string newRole = item.User.Role == "Admin" ? "Customer" : "Admin";
            string question = newRole == "Admin"
                ? $"לתת ל-{item.Username} הרשאת מנהל?"
                : $"להסיר מ-{item.Username} את הרשאת המנהל?";

            if (!await ShowConfirmAsync("שינוי הרשאה", question, "כן", "ביטול"))
                return;

            try
            {
                await _databaseService.SetUserRoleAsync(item.User, newRole);
                item.Refresh();
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "הפעולה נכשלה", "אישור");
            }
        }

        public async Task DeleteUserAsync(UserItemViewModel item)
        {
            if (!await ShowConfirmAsync("מחיקת משתמש", $"למחוק את {item.Username}?", "מחק", "ביטול"))
                return;

            try
            {
                await _databaseService.DeleteUserAsync(item.User);
                Users.Remove(item);
                await LoadStatsAsync();
            }
            catch (Exception)
            {
                await ShowAlertAsync("שגיאה", "המחיקה נכשלה", "אישור");
            }
        }
    }
}
