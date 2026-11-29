using ViewModels;

namespace Views
{
    public partial class FavoritesPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public FavoritesPage() : this(new FavoritesViewModel())
        {
        }

        public FavoritesPage(FavoritesViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
