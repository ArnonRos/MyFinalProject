using System.Windows.Input;

namespace ViewModels
{
    public class ContactViewModel : BaseViewModel
    {
        public ICommand SendCommand { get; }

        public ContactViewModel()
        {
            Title = "צור קשר";
            Description = "המשתמש יכול לשלוח הודעה או שאלה למפתח האפליקציה.";

            SendCommand = new Command(async () => await ShowAlertAsync("הודעה", "שליחת ההודעה תמומש בשלב הבא של הפרויקט", "אישור"));
        }
    }
}
