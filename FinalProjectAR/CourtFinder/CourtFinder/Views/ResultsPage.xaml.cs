using ViewModels;

namespace Views
{
    public partial class ResultsPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public ResultsPage() : this(new ResultsViewModel())
        {
        }

        public ResultsPage(ResultsViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
