using System.Windows.Input;
using Models;

namespace ViewModels
{
    // ViewModel של שורה אחת ברשימת המשתמשים במסך הניהול
    public class UserItemViewModel : BaseViewModel
    {
        public User User { get; }

        public string Username => User.Username;
        public string Email => User.Email;
        public string RoleText => User.Role == "Admin" ? "מנהל" : "משתמש רשום";
        public string StatusText => User.IsBlocked ? "חסום" : "פעיל";

        // הטקסט על הכפתורים משתנה לפי מצב המשתמש
        public string BlockButtonText => User.IsBlocked ? "בטל חסימה" : "חסום";
        public string RoleButtonText => User.Role == "Admin" ? "הסר ניהול" : "הפוך למנהל";

        // המנהל לא יכול לחסום, למחוק או לשנות את עצמו
        public bool CanManage => User.Id != AppSession.CurrentUser?.Id;

        public ICommand ToggleBlockCommand { get; }
        public ICommand ToggleAdminCommand { get; }
        public ICommand DeleteCommand { get; }

        public UserItemViewModel(User user, AdminViewModel parent)
        {
            User = user;

            ToggleBlockCommand = new Command(async () => await parent.ToggleBlockAsync(this));
            ToggleAdminCommand = new Command(async () => await parent.ToggleAdminAsync(this));
            DeleteCommand = new Command(async () => await parent.DeleteUserAsync(this));
        }

        // מעדכן את המסך אחרי שהמשתמש השתנה
        public void Refresh()
        {
            OnPropertyChanged(nameof(RoleText));
            OnPropertyChanged(nameof(StatusText));
            OnPropertyChanged(nameof(BlockButtonText));
            OnPropertyChanged(nameof(RoleButtonText));
        }
    }
}
