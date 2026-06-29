using System.Windows;
using DTportal.Data;
using DTportal.Views;

namespace DTportal;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Dok traje prijava ne želimo da se aplikacija ugasi kad se
        // login prozor zatvori (jer je on tada poslednji otvoren prozor).
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        // Globalni hvatač grešaka da aplikacija ne pukne tiho
        DispatcherUnhandledException += (s, ex) =>
        {
            MessageBox.Show("Greška: " + ex.Exception.Message, "DTportal",
                MessageBoxButton.OK, MessageBoxImage.Error);
            ex.Handled = true;
        };

        Database.Init();

        var login = new LoginWindow();
        if (login.ShowDialog() == true && Session.JeUlogovan)
        {
            var main = new Views.MainWindow();
            MainWindow = main;
            // Od sada se aplikacija gasi tek kad se zatvori glavni prozor.
            ShutdownMode = ShutdownMode.OnMainWindowClose;
            main.Show();
        }
        else
        {
            Shutdown();
        }
    }
}
