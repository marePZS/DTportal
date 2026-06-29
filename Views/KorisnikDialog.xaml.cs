using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using DTportal.Data;
using DTportal.Models;

namespace DTportal.Views;

public partial class KorisnikDialog : Window
{
    private readonly DataService _data = new();
    private readonly Korisnik? _postojeci;

    // Rezultat
    public string ImePrezime { get; private set; } = "";
    public string KorisnickoIme { get; private set; } = "";
    public string Lozinka { get; private set; } = "";
    public Uloga Uloga { get; private set; }
    public bool Aktivan { get; private set; } = true;

    public KorisnikDialog(Korisnik? postojeci = null)
    {
        InitializeComponent();
        _postojeci = postojeci;

        cmbUloga.ItemsSource = Enum.GetValues<Uloga>()
            .Select(u => new { Vrednost = u, Opis = u.Opis() }).ToList();
        cmbUloga.DisplayMemberPath = "Opis";
        cmbUloga.SelectedValuePath = "Vrednost";
        cmbUloga.SelectedIndex = 0;

        if (_postojeci is not null)
        {
            lblNaslov.Text = "Izmena korisnika";
            lblLozinka.Text = "Nova lozinka (ostavite prazno da se ne menja)";
            txtIme.Text = _postojeci.ImePrezime;
            txtKorisnicko.Text = _postojeci.KorisnickoIme;
            txtKorisnicko.IsEnabled = false; // korisničko ime se ne menja
            cmbUloga.SelectedValue = _postojeci.Uloga;
            chkAktivan.IsChecked = _postojeci.Aktivan;
        }
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        string ime = txtIme.Text.Trim();
        string ki = txtKorisnicko.Text.Trim();
        string loz = txtLozinka.Text;
        var uloga = (Uloga)cmbUloga.SelectedValue;
        bool aktivan = chkAktivan.IsChecked == true;
        bool izmena = _postojeci is not null;

        if (string.IsNullOrWhiteSpace(ime))
        {
            Greska("Unesite ime i prezime.");
            return;
        }

        // Korisničko ime: ime.prezime (mala slova)
        if (!izmena && !Regex.IsMatch(ki, @"^[a-z]+\.[a-z]+$"))
        {
            Greska("Korisničko ime mora biti u formatu ime.prezime (samo mala slova).");
            return;
        }

        if (!izmena && _data.KorisnickoImePostoji(ki))
        {
            Greska("Korisničko ime već postoji.");
            return;
        }

        // Lozinka: mala slova i brojevi. Pri izmeni je opciona.
        if (!izmena || !string.IsNullOrEmpty(loz))
        {
            if (!Regex.IsMatch(loz, @"^[a-z0-9]+$"))
            {
                Greska("Lozinka sme da sadrži samo mala slova i brojeve.");
                return;
            }
        }

        ImePrezime = ime;
        KorisnickoIme = ki;
        Lozinka = loz;
        Uloga = uloga;
        Aktivan = aktivan;

        DialogResult = true;
        Close();
    }

    private void Greska(string poruka)
    {
        lblGreska.Text = poruka;
        lblGreska.Visibility = Visibility.Visible;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
