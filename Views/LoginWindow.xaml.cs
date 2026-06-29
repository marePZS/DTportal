using System.Windows;
using System.Windows.Input;
using DTportal.Data;

namespace DTportal.Views;

public partial class LoginWindow : Window
{
    private readonly DataService _data = new();

    public LoginWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => txtUser.Focus();
    }

    private void TitleBar_Drag(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left) DragMove();
    }

    private void Login_Click(object sender, RoutedEventArgs e) => PokusajPrijavu();

    private void Pass_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) PokusajPrijavu();
    }

    private void PokusajPrijavu()
    {
        lblError.Visibility = Visibility.Collapsed;
        string ki = txtUser.Text.Trim();
        string loz = txtPass.Password;

        if (string.IsNullOrWhiteSpace(ki) || string.IsNullOrWhiteSpace(loz))
        {
            Greska("Unesite korisničko ime i lozinku.");
            return;
        }

        var korisnik = _data.Prijava(ki, loz);
        if (korisnik is null)
        {
            Greska("Pogrešno korisničko ime ili lozinka.");
            return;
        }

        Session.Korisnik = korisnik;
        DialogResult = true;
        Close();
    }

    private void Greska(string poruka)
    {
        lblError.Text = poruka;
        lblError.Visibility = Visibility.Visible;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }

    private void Zaboravljena_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show(
            "Za resetovanje lozinke obratite se administratoru sistema.\n\n" +
            "Administrator može da postavi novu lozinku kroz modul „Imenik korisnika”.",
            "Zaboravljena lozinka", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
