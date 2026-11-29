using ViewModels;

namespace Views
{
    public partial class UpdateDetailsPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public UpdateDetailsPage() : this(new UpdateDetailsViewModel())
        {
        }

        public UpdateDetailsPage(UpdateDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
