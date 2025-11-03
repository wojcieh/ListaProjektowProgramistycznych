using System.Collections.ObjectModel;

namespace ListaProjektowProgramistycznych
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<Project> Projects { get; set; }
        public MainPage()
        {
            InitializeComponent();
            Projects = new ObservableCollection<Project>
            {
                new Project {Title = "Aplikacja Ankietowa", Technology=".Net MAUI", Difficulty = 2, Status="Ukończony"},
                new Project {Title = "Sortowanie Konsola", Technology="C#", Difficulty = 3, Status="Ukończony"},
                new Project {Title = "Rejestrowanie użytkowników", Technology="Xamarin", Difficulty = 4, Status="W trakcie"},
                new Project {Title = "Baza Danych SQL", Technology="SQL", Difficulty = 5, Status="Do zrobienia"},
                new Project {Title = "Pomoc Pace", Technology=".Net MAUI", Difficulty = 1, Status="Ukończony"},

            };
            BindingContext = this;
        }

     
    }
}
