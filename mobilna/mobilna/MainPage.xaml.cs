using System.Collections.ObjectModel;


namespace mobilna
{
    public partial class MainPage : ContentPage
    {

        public ObservableCollection<Notatka> Collection { get; set; }
        public MainPage()
        {
            InitializeComponent();

            Collection = new ObservableCollection<Notatka>()
            {
                new Notatka("Zakupy: chleb, maslo, ser"),
                new Notatka("Do zrobienia: obiad, umyc podlogi"),
                new Notatka("weekend: kino, spacer z psem")
            };

            BindingContext = this;
        }

        private void Dodaj_Clicked(object sender, EventArgs e)
        {
            Notatka not = new Notatka(NowyElement.Text);
            Collection.Add(not);
            NowyElement.Text = "";
        }
    }

    public class Notatka
    { 

        public string Tytul {  get; set; }
        public Notatka(string newTytul)
        {
            Tytul = newTytul;
        }
    }
}
