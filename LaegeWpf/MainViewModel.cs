using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace LaegeWpf;

public class OrdinationItem
{
    public string Laegemiddel { get; set; } = "";
    public string Dosis { get; set; } = "";
    public int AntalUdleveringer { get; set; }
}

public class MainViewModel : INotifyPropertyChanged
{
    private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:5001/") };

    public string Ydernummer { get; set; } = "1001";
    public string Cpr { get; set; } = "";
    public int? ApotekId { get; set; } = null;
    public string OprettetDato { get; set; } = DateTime.Now.ToString("yyyy-MM-dd");
    public ObservableCollection<OrdinationItem> Ordinationer { get; set; } = new();
    public string NewLaegemiddel { get; set; } = "";
    public string NewDosis { get; set; } = "";
    public int NewAntal { get; set; } = 1;

    public async Task OpretRecept()
    {
        var dto = new
        {
            Ydernummer,
            Cpr,
            ApotekId = ApotekId == 0 ? null : ApotekId,
            Oprettet = OprettetDato,
            Ordinationer
        };

        var response = await _http.PostAsJsonAsync("api/laege/create", dto);
        response.EnsureSuccessStatusCode();
    }

    public void AddOrdination()
    {
        Ordinationer.Add(new OrdinationItem
        {
            Laegemiddel = NewLaegemiddel,
            Dosis = NewDosis,
            AntalUdleveringer = NewAntal
        });

        NewLaegemiddel = "";
        NewDosis = "";
        NewAntal = 1;
        OnPropertyChanged(nameof(NewLaegemiddel));
        OnPropertyChanged(nameof(NewDosis));
        OnPropertyChanged(nameof(NewAntal));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
