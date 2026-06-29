using System.Windows.Controls;
using DTportal.Data;

namespace DTportal.Views;

public partial class MonteriView : UserControl
{
    private readonly DataService _data = new();

    public MonteriView()
    {
        InitializeComponent();
        Loaded += (_, _) => grid.ItemsSource = _data.SviMonteri();
    }
}
