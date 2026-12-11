using System.Windows.Input;
using Models;

namespace ViewModels
{
    public class AdminViewModel : BaseViewModel
    {
        private readonly AdminStats _stats;

        public List<string> Users { get; } = new() { "dan123", "noa_s", "yossi99" };

        public string UsersCountText => $"מספר משתמשים: {_stats.TotalUsers}";
        public string CourtsCountText => $"מספר מגרשים במערכת: {_stats.TotalCourts}";

        public ICommand DeleteUserCommand { get; }

        public AdminViewModel()
        {
            Title = "ניהול";
            Description = "מסך למנהל המערכת. מציג נתונים כלליים על האפליקציה ורשימת משתמשים.";

            var prices = SampleData.GetPrices();
            _stats = new AdminStats
            {
                TotalUsers = Users.Count,
                TotalCourts = SampleData.GetCourts().Count,
                TotalPrices = prices.Count,
                AveragePrice = prices.Average(p => p.PricePerHour)
            };

            DeleteUserCommand = new Command(async () => await ShowAlertAsync("הודעה", "מחיקת משתמש תמומש בשלב הבא של הפרויקט", "אישור"));
        }
    }
}
