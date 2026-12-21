using ViewModels;

namespace Views
{
    public partial class CourtDetailsPage : ContentPage
    {
        public CourtDetailsPage(CourtDetailsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
