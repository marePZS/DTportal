using System.Windows;
using System.Windows.Controls;
using DTportal.Data;
using DTportal.Models;

namespace DTportal.Views;

public partial class VestiView : UserControl
{
    private readonly DataService _data = new();

    public VestiView()
    {
        InitializeComponent();
        Loaded += (_, _) =>
        {
            // Dodavanje vesti je dozvoljeno samo administratoru i dispečeru
            var u = Session.Korisnik?.Uloga;
            if (u == Uloga.Administrator || u == Uloga.Dispecer)
                btnNova.Visibility = Visibility.Visible;

            Ucitaj();
        };
    }

    private void Ucitaj()
    {
        var vesti = _data.SveVesti();
        ic.ItemsSource = vesti;
        lblInfo.Text = $"Ukupno objava: {vesti.Count}";
    }

    private void Nova_Click(object sender, RoutedEventArgs e)
    {
        txtNaslov.Text = "";
        txtTekst.Text = "";
        formPanel.Visibility = Visibility.Visible;
        txtNaslov.Focus();
    }

    private void Otkazi_Click(object sender, RoutedEventArgs e)
        => formPanel.Visibility = Visibility.Collapsed;

    private void Sacuvaj_Click(object sender, RoutedEventArgs e)
    {
        string naslov = txtNaslov.Text.Trim();
        string tekst = txtTekst.Text.Trim();

        if (string.IsNullOrWhiteSpace(naslov) || string.IsNullOrWhiteSpace(tekst))
        {
            MessageBox.Show("Unesite naslov i tekst vesti.", "DTportal",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _data.DodajVest(naslov, tekst, Session.Korisnik?.ImePrezime ?? "Nepoznat");
        formPanel.Visibility = Visibility.Collapsed;
        Ucitaj();
    }
}
