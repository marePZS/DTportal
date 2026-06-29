using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace DTportal.Views;

public partial class HelpWindow : Window
{
    public HelpWindow()
    {
        InitializeComponent();
        Izgradi();
    }

    private void Izgradi()
    {
        Sekcija("Šta je DTportal?",
            "DTportal je sistem dispečerskog centra toplane za prijem i obradu reklamacija, " +
            "pitanja, primedbi, pohvala i zahteva korisnika daljinskog grejanja.");

        Sekcija("Prijava na sistem",
            "Unesite korisničko ime i lozinku na ekranu za prijavu. Boja oznake pored vašeg " +
            "imena u gornjem desnom uglu označava vašu ulogu (crvena — administrator, " +
            "ljubičasta — dispečer, narandžasta — majstor, zelena — klijent). " +
            "Klikom na oznaku otvarate meni sa opcijama Pomoć, Odjava i Izlaz.");

        Sekcija("Prijem",
            "Izaberite tip prijave (reklamacija, pitanje, primedba, pohvala, prijava, zahtev), " +
            "popunite podatke o korisniku i opis, pa kliknite na dugme za dodavanje. " +
            "Polja Status, Monter i Kanal prijema dostupna su samo administratoru i dispečeru.");

        Sekcija("Reklamacije",
            "Pregled svih prijava po tipu. Možete dodeliti montera, promeniti status i izvesti " +
            "listu u CSV. Brisanje prijava može samo administrator.");

        Sekcija("Imenik korisnika",
            "Administrator ovde kreira, menja i briše korisnike sistema. " +
            "Korisničko ime mora biti u formatu ime.prezime (mala slova), a lozinka sme da " +
            "sadrži samo mala slova i brojeve.");

        Sekcija("Uloge i prava",
            "Administrator — pun pristup, upravljanje korisnicima i brisanje prijava.\n" +
            "Dispečer — obrada prijava, dodela montera i promena statusa (bez brisanja).\n" +
            "Majstor — pregled i prijem, bez izbora statusa/montera/kanala.\n" +
            "Klijent — samo podnošenje prijava, toplotni izvori, mapa i vesti.");

        Sekcija("Ostali moduli",
            "Mapa prikazuje područje grada. Vesti sadrže obaveštenja (dodavanje samo " +
            "administrator i dispečer). Toplotni izvori su planirani za buduće proširenje.");
    }

    private void Sekcija(string naslov, string tekst)
    {
        sadrzaj.Children.Add(new TextBlock
        {
            Text = naslov,
            FontSize = 15,
            FontWeight = FontWeights.SemiBold,
            Foreground = new SolidColorBrush(Color.FromRgb(0x1E, 0x1E, 0x1E)),
            Margin = new Thickness(0, 14, 0, 4)
        });
        sadrzaj.Children.Add(new TextBlock
        {
            Text = tekst,
            FontSize = 13,
            TextWrapping = TextWrapping.Wrap,
            LineHeight = 20,
            Foreground = new SolidColorBrush(Color.FromRgb(0x55, 0x55, 0x55))
        });
    }

    private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();
}
