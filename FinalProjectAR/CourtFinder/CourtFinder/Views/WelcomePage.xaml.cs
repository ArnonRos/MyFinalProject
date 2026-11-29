using ViewModels;

namespace Views
{
    public partial class WelcomePage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public WelcomePage() : this(new WelcomeViewModel())
        {
        }

        public WelcomePage(WelcomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
