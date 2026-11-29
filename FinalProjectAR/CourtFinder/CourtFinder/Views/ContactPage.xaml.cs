using ViewModels;

namespace Views
{
    public partial class ContactPage : ContentPage
    {
        /// <summary>
        /// בנאי ברירת מחדל שמאפשר ל-DataTemplate ב-AppShell ליצור את הדף
        /// </summary>
        public ContactPage() : this(new ContactViewModel())
        {
        }

        public ContactPage(ContactViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
