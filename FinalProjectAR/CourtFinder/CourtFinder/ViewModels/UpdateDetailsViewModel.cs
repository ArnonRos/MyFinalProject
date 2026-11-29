using System.Windows.Input;

namespace ViewModels
{
    public class UpdateDetailsViewModel : BaseViewModel
    {
        public ICommand SaveDetailsCommand { get; }
        public ICommand ChangePasswordCommand { get; }

        public UpdateDetailsViewModel()
        {
            Title = "עדכון פרטים וסיסמה";
            Description = "המשתמש יכול לשנות את הפרטים האישיים שלו ולעדכן סיסמה.";

            SaveDetailsCommand = new Command(async () => await ShowAlertAsync("הודעה", "שמירת הפרטים תמומש בשלב הבא של הפרויקט", "אישור"));
            ChangePasswordCommand = new Command(async () => await ShowAlertAsync("הודעה", "עדכון הסיסמה יתמומש בשלב הבא של הפרויקט", "אישור"));
        }
    }
}
