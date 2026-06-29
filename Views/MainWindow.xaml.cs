using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using DTportal.Models;

namespace DTportal.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        userMenu.PlacementTarget = userBadge;
        Loaded += (_, _) =>
        {
            PostaviKorisnika();
            Prikazi("prijem");
        };
    }

    // Prikaz imena i uloge prijavljenog korisnika + prava pristupa tabovima
    private void PostaviKorisnika()
    {
        var k = Session.Korisnik;
        if (k is null) return;

        lblKorisnik.Text = $"{k.ImePrezime} — {k.Uloga.Opis()}";
        Title = $"DTportal — {k.ImePrezime} ({k.Uloga.Opis()})";
        try
        {
            var boja = (Color)ColorConverter.ConvertFromString(k.Uloga.BojaHex());
            userBadge.Background = new SolidColorBrush(boja);
        }
        catch { /* fallback ostaje siva */ }

        PrimeniPrava(k.Uloga);
    }

    // Klijent ne vidi: Reklamacije, Imenik korisnika, Monteri/Serviseri
    private void PrimeniPrava(Uloga uloga)
    {
        bool klijent = uloga == Uloga.Klijent;
        foreach (var child in toolbar.Children)
        {
            if (child is ToggleButton t)
            {
                string tag = t.Tag?.ToString() ?? "";
                if (klijent && (tag == "lista" || tag == "imenik" || tag == "monteri"))
                    t.Visibility = Visibility.Collapsed;
            }
        }
    }

    // ---------- Toolbar navigacija ----------
    private void Toolbar_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not ToggleButton tb) return;
        OznaciAktivan(tb);
        Prikazi(tb.Tag?.ToString() ?? "prijem");
    }

    private void OznaciAktivan(ToggleButton aktivan)
    {
        foreach (var child in toolbar.Children)
            if (child is ToggleButton t) t.IsChecked = ReferenceEquals(t, aktivan);
    }

    private void Aktiviraj(string tag)
    {
        foreach (var child in toolbar.Children)
            if (child is ToggleButton t)
                t.IsChecked = (t.Tag?.ToString() == tag);
        Prikazi(tag);
    }

    private void Prikazi(string tag)
    {
        content.Content = tag switch
        {
            "prijem"    => new PrijemView(),
            "lista"     => new ListaView(),
            "izvori"    => new IzvoriView(),
            "mapa"      => new MapaView(),
            "monteri"   => new MonteriView(),
            "imenik"    => new ImenikView(),
            "vesti"     => new VestiView(),
            _           => new PrijemView()
        };
    }

    // ---------- Padajući meni korisnika ----------
    private void Badge_Click(object sender, RoutedEventArgs e)
        => userMenu.IsOpen = !userMenu.IsOpen;

    private void Pomoc_Click(object sender, RoutedEventArgs e)
    {
        userMenu.IsOpen = false;
        new HelpWindow { Owner = this }.ShowDialog();
    }

    private void Odjava_Click(object sender, RoutedEventArgs e)
    {
        userMenu.IsOpen = false;
        Session.Korisnik = null;

        // Sakrij trenutni prozor
        this.Hide();

        var login = new LoginWindow();
        if (login.ShowDialog() == true && Session.JeUlogovan)
        {
            // Prikaži ponovo MainWindow sa novim korisnikom
            this.Show();
            PostaviKorisnika();
            Aktiviraj("prijem");
        }
        else
        {
            // Zatvori aplikaciju ako login nije uspešan
            Application.Current.Shutdown();
        }
    }

    private void Izlaz_Click(object sender, RoutedEventArgs e) => Application.Current.Shutdown();
}
