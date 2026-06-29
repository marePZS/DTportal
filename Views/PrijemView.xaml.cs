using System.Windows;
using System.Windows.Controls;
using DTportal.Data;
using DTportal.Models;

namespace DTportal.Views;

public partial class PrijemView : UserControl
{
    private readonly DataService _data = new();
    private TipPrijave _tip = TipPrijave.Reklamacija;

    public PrijemView()
    {
        InitializeComponent();
        Loaded += PrijemView_Loaded;
    }

    private void PrijemView_Loaded(object sender, RoutedEventArgs e)
    {
        cmbStatus.ItemsSource = Enum.GetValues<StatusPrijave>()
            .Select(s => new { Vrednost = s, Opis = s.Opis() }).ToList();
        cmbStatus.DisplayMemberPath = "Opis";
        cmbStatus.SelectedValuePath = "Vrednost";
        cmbStatus.SelectedIndex = 0;

        cmbKanal.ItemsSource = Enum.GetValues<KanalPrijema>().ToList();
        cmbKanal.SelectedIndex = 0;

        var monteri = new List<Monter> { new() { Id = 0, ImePrezime = "(nije dodeljen)" } };
        monteri.AddRange(_data.SviMonteri());
        cmbMonter.ItemsSource = monteri;
        cmbMonter.SelectedIndex = 0;

        // Status, montera i kanal prijema biraju samo administrator i dispečer
        var u = Session.Korisnik?.Uloga;
        if (u != Uloga.Administrator && u != Uloga.Dispecer)
            panelDodatno.Visibility = Visibility.Collapsed;

        PostaviTip(TipPrijave.Reklamacija);
    }

    private void Tip_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button b && Enum.TryParse<TipPrijave>(b.Tag?.ToString(), out var t))
            PostaviTip(t);
    }

    private void PostaviTip(TipPrijave tip)
    {
        _tip = tip;
        string naziv = tip.Opis();
        lblNaslov.Text = $"{naziv} kupca";
        lblNaslovPolja.Text = $"Naslov ({naziv.ToLower()})";
        lblTekst.Text = $"Tekst ({naziv.ToLower()})";
        btnDodaj.Content = $"+ Dodaj {naziv.ToLower()}";
    }

    private void Dodaj_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtIme.Text))
        {
            MessageBox.Show("Polje 'Ime i Prezime' je obavezno.", "Validacija",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(txtNaslovPolja.Text))
        {
            MessageBox.Show("Naslov je obavezan.", "Validacija",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !txtEmail.Text.Contains('@'))
        {
            MessageBox.Show("E-mail nije ispravan.", "Validacija",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int? monterId = null;
        if (cmbMonter.SelectedItem is Monter m && m.Id != 0) monterId = m.Id;

        var p = new Prijava
        {
            Tip = _tip,
            ImePrezime = txtIme.Text.Trim(),
            Adresa = txtAdresa.Text.Trim(),
            Telefon = txtTelefon.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            Naslov = txtNaslovPolja.Text.Trim(),
            Tekst = txtTekst.Text.Trim(),
            Status = cmbStatus.SelectedValue is StatusPrijave s ? s : StatusPrijave.Nova,
            Kanal = cmbKanal.SelectedItem is KanalPrijema k ? k : KanalPrijema.Portal,
            MonterId = monterId
        };

        _data.DodajPrijavu(p);
        MessageBox.Show($"{_tip.Opis()} je uspešno sačuvana.", "DTportal",
            MessageBoxButton.OK, MessageBoxImage.Information);
        Ocisti();
    }

    private void Ocisti()
    {
        txtIme.Clear(); txtAdresa.Clear(); txtTelefon.Clear();
        txtEmail.Clear(); txtNaslovPolja.Clear(); txtTekst.Clear();
        cmbStatus.SelectedIndex = 0;
        cmbMonter.SelectedIndex = 0;
        cmbKanal.SelectedIndex = 0;
    }
}
