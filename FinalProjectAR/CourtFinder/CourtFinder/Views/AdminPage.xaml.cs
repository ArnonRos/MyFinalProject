using ViewModels;

namespace Views
{
    public partial class AdminPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public AdminPage() : this(new AdminViewModel())
        {
        }

        public AdminPage(AdminViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
