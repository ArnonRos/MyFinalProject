using System.Windows.Input;
using Models;

namespace ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        public List<string> Users { get; } = new() { "dan123", "noa_s", "yossi99" };

        public string UsersCountText => $"מספר משתמשים: {Users.Count}";
        public string CourtsCountText => $"מספר מגרשים במערכת: {SampleData.GetCourts().Count}";

        public ICommand DeleteUserCommand { get; }

        public AdminViewModel()
        {
            Title = "ניהול";
            Description = "מסך למנהל המערכת. מציג נתונים כלליים על האפליקציה ורשימת משתמשים.";

            DeleteUserCommand = new Command(async () => await ShowAlertAsync("הודעה", "מחיקת משתמש תמומש בשלב הבא של הפרויקט", "אישור"));
        }
    }
}
