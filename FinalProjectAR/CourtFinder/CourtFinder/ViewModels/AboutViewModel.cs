namespace ViewModels
{
    public class AboutViewModel : BaseViewModel
    {
        public string VersionText { get; } = "גרסה 1.0";

        public AboutViewModel()
        {
            Title = "אודות";
            Description = "מסך שמספר על האפליקציה, למה נוצרה ומי יצר אותה.";
        }
    }
}
