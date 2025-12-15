using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows;

namespace AdminWpf;

public partial class MainWindow : Window
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:5001/") };

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void CloseExpired_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var response = await _http.PostAsync("api/admin/close-expired", null);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<CloseResult>();
            ResultText.Text = $"Lukkede recepter: {result?.closed ?? 0}";
        }
        catch (Exception ex)
        {
            ResultText.Text = "Fejl: " + ex.Message;
        }
    }
}

public class CloseResult
{
    public int closed { get; set; }
}
