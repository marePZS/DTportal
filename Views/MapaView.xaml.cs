using System.Windows;
using System.Windows.Controls;

namespace DTportal.Views;

public partial class MapaView : UserControl
{
    // Novi Sad
    private const string MapUrl =
        "https://www.openstreetmap.org/export/embed.html?" +
        "bbox=19.78%2C45.21%2C19.90%2C45.28&layer=mapnik&marker=45.2671%2C19.8335";

    public MapaView()
    {
        InitializeComponent();
        Loaded += MapaView_Loaded;
    }

    private async void MapaView_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await web.EnsureCoreWebView2Async();
            web.Source = new Uri(MapUrl);
        }
        catch
        {
            web.Visibility = Visibility.Collapsed;
            lblFallback.Visibility = Visibility.Visible;
        }
    }
}
