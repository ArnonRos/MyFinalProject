using ViewModels;

namespace Views
{
    public partial class AboutPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public AboutPage() : this(new AboutViewModel())
        {
        }

        public AboutPage(AboutViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
