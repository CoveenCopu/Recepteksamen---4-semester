using System;
using System.Windows;

namespace LaegeWpf;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;
    }

    private async void CreateRecept_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            await _vm.OpretRecept();
            MessageBox.Show("Recept oprettet.", "OK", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Fejl", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddOrdination_Click(object sender, RoutedEventArgs e)
    {
        _vm.AddOrdination();
    }
}
