using ViewModels;

namespace Views
{
    public partial class CourtDetailsPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public CourtDetailsPage() : this(new CourtDetailsViewModel())
        {
        }

        public CourtDetailsPage(CourtDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
