using System.Windows;
using System.Windows.Controls;
using DTportal.Data;
using DTportal.Models;

namespace DTportal.Views;

public partial class ImenikView : UserControl
{
    private readonly DataService _data = new();

    public ImenikView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            // CRUD nad korisnicima je dozvoljen samo administratoru
            if (Session.Korisnik?.Uloga == Uloga.Administrator)
                panelAkcije.Visibility = Visibility.Visible;
            Ucitaj();
        };
    }

    private void Ucitaj() => grid.ItemsSource = _data.SviKorisnici();

    private Korisnik? Selektovan()
    {
        if (grid.SelectedItem is Korisnik k) return k;
        MessageBox.Show("Izaberite korisnika iz tabele.", "DTportal",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private void Novi_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new KorisnikDialog { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true)
        {
            _data.DodajKorisnika(dlg.KorisnickoIme, dlg.Lozinka, dlg.ImePrezime, dlg.Uloga);
            Ucitaj();
        }
    }

    private void Izmeni_Click(object sender, RoutedEventArgs e)
    {
        var k = Selektovan();
        if (k is null) return;

        var dlg = new KorisnikDialog(k) { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true)
        {
            string? novaLoz = string.IsNullOrEmpty(dlg.Lozinka) ? null : dlg.Lozinka;
            _data.IzmeniKorisnika(k.Id, dlg.ImePrezime, dlg.Uloga, dlg.Aktivan, novaLoz);
            Ucitaj();
        }
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        var k = Selektovan();
        if (k is null) return;

        if (k.Id == Session.Korisnik?.Id)
        {
            MessageBox.Show("Ne možete obrisati nalog kojim ste trenutno prijavljeni.", "DTportal",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (MessageBox.Show($"Obrisati korisnika „{k.ImePrezime}”?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            _data.ObrisiKorisnika(k.Id);
            Ucitaj();
        }
    }

    private void Grid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (Session.Korisnik?.Uloga == Uloga.Administrator && grid.SelectedItem is Korisnik)
            Izmeni_Click(sender, e);
    }
}
