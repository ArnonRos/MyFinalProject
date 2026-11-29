using System.Windows.Input;

namespace ViewModels
{
    public class CourtDetailsViewModel : BaseViewModel
    {
        public string Name { get; } = "מגרש כדורגל קטן";
        public string Address { get; } = "כתובת: רחוב הדוגמה 5, רעננה";
        public string Surface { get; } = "סוג משטח: דשא סינתטי";
        public string PriceText { get; } = "מחיר: 220 ₪ לשעה";
        public string Hours { get; } = "שעות פעילות: 08:00 - 23:00";

        public ICommand AddToFavoritesCommand { get; }
        public ICommand OpenBookingSiteCommand { get; }

        public CourtDetailsViewModel()
        {
            Title = "פרטי מגרש";
            Description = "מציג את כל המידע על מגרש אחד: כתובת, סוג משטח, מחיר ושעות פעילות.";

            AddToFavoritesCommand = new Command(async () => await ShowAlertAsync("הודעה", "המגרש יתווסף למועדפים בשלב הבא של הפרויקט", "אישור"));
            OpenBookingSiteCommand = new Command(async () => await ShowAlertAsync("הודעה", "כאן יהיה מעבר לאתר ההזמנה בשלב הבא של הפרויקט", "אישור"));
        }
    }
}
