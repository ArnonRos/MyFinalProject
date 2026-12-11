using System.Windows.Input;
using Models;

namespace ViewModels
{
    public class ResultsViewModel : BaseViewModel
    {
        public List<CourtPriceDisplay> Courts { get; } = SampleData.GetCourtPriceDisplays();

        public string CheapestText
        {
            get
            {
                var cheapest = Courts.MinBy(c => c.Price);
                return cheapest == null ? "" : $"הכי משתלם: {cheapest.Name} ({cheapest.PriceText}, {cheapest.Source})";
            }
        }

        public ICommand OpenDetailsCommand { get; }

        public ResultsViewModel()
        {
            Title = "תוצאות חיפוש";
            Description = "מציג את המגרשים שנמצאו באזור, עם המחיר והאפליקציה שמציעה אותו, כדי להשוות ביניהם.";

            OpenDetailsCommand = new Command(async () => await Shell.Current.GoToAsync("CourtDetailsPage"));
        }
    }
}
