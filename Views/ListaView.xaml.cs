using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using DTportal.Data;
using DTportal.Models;

namespace DTportal.Views;

public partial class ListaView : UserControl
{
    private readonly DataService _data = new();
    private TipPrijave _tekuciTip = TipPrijave.Reklamacija;

    public ListaView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            // Brisanje prijava je dozvoljeno samo administratoru
            if (Session.Korisnik?.Uloga != Uloga.Administrator)
                btnObrisi.Visibility = Visibility.Collapsed;
            Ucitaj();
        };
    }

    private void Tab_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton rb && Enum.TryParse<TipPrijave>(rb.Tag?.ToString(), out var t))
        {
            _tekuciTip = t;
            if (IsLoaded) Ucitaj();
        }
    }

    private void Ucitaj()
    {
        grid.ItemsSource = _data.Prijave(_tekuciTip);
    }

    private Prijava? Selektovana()
    {
        if (grid.SelectedItem is Prijava p) return p;
        MessageBox.Show("Izaberite stavku iz tabele.", "DTportal",
            MessageBoxButton.OK, MessageBoxImage.Information);
        return null;
    }

    private void Dodeli_Click(object sender, RoutedEventArgs e)
    {
        var p = Selektovana();
        if (p is null) return;

        var monteri = _data.SviMonteri();
        if (monteri.Count == 0) return;

        var dlg = new SelectDialog("Izaberite montera:", monteri, "ImePrezime") { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true && dlg.Izabrano is Monter m)
        {
            _data.DodeliMontera(p.Id, m.Id);
            Ucitaj();
        }
    }

    private void Status_Click(object sender, RoutedEventArgs e)
    {
        var p = Selektovana();
        if (p is null) return;

        var statusi = Enum.GetValues<StatusPrijave>()
            .Select(s => new StavkaStatusa(s)).ToList();
        var dlg = new SelectDialog("Izaberite novi status:", statusi, "Opis") { Owner = Window.GetWindow(this) };
        if (dlg.ShowDialog() == true && dlg.Izabrano is StavkaStatusa ss)
        {
            _data.PromeniStatus(p.Id, ss.Vrednost);
            Ucitaj();
        }
    }

    private void Obrisi_Click(object sender, RoutedEventArgs e)
    {
        var p = Selektovana();
        if (p is null) return;

        if (MessageBox.Show($"Obrisati prijavu #{p.Id}?", "Potvrda",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
        {
            _data.Obrisi(p.Id);
            Ucitaj();
        }
    }

    private void Osvezi_Click(object sender, RoutedEventArgs e) => Ucitaj();

    private void Export_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SaveFileDialog
        {
            Filter = "CSV fajl (*.csv)|*.csv",
            FileName = $"prijave_{_tekuciTip}_{DateTime.Now:yyyyMMdd}.csv"
        };
        if (dlg.ShowDialog() != true) return;

        var sb = new StringBuilder();
        sb.AppendLine("Broj;Tip;Ime i Prezime;Telefon;Email;Naslov;Status;Monter;Datum");
        foreach (var p in _data.Prijave(_tekuciTip))
        {
            sb.AppendLine($"{p.BrojPrijave};{p.Tip.Opis()};{p.ImePrezime};{p.Telefon};" +
                          $"{p.Email};{p.Naslov};{p.StatusOpis};{p.MonterIme};{p.DatumPrikaz}");
        }
        File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
        MessageBox.Show("Lista je izvezena u CSV.", "DTportal",
            MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Grid_DoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (grid.SelectedItem is Prijava p)
        {
            MessageBox.Show(
                $"Broj: {p.BrojPrijave}\nTip: {p.Tip.Opis()}\nKupac: {p.ImePrezime}\n" +
                $"Adresa: {p.Adresa}\nTelefon: {p.Telefon}\nEmail: {p.Email}\n" +
                $"Status: {p.StatusOpis}\nMonter: {p.MonterIme}\nKanal: {p.Kanal}\n" +
                $"Datum: {p.DatumPrikaz}\n\nNaslov: {p.Naslov}\n\n{p.Tekst}",
                "Detalji prijave", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private record StavkaStatusa(StatusPrijave Vrednost)
    {
        public string Opis => Vrednost.Opis();
    }
}
