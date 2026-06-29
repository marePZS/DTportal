using System.Collections;
using System.Windows;

namespace DTportal.Views;

public partial class SelectDialog : Window
{
    public object? Izabrano => cmb.SelectedItem;

    public SelectDialog(string pitanje, IEnumerable stavke, string? displayPath = null)
    {
        InitializeComponent();
        lblPitanje.Text = pitanje;
        if (displayPath is not null) cmb.DisplayMemberPath = displayPath;
        cmb.ItemsSource = stavke;
        cmb.SelectedIndex = 0;
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
