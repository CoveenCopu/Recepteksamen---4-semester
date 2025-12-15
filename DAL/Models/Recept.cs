namespace DAL.Models;

public class Recept
{
    public int Id { get; set; }
    public string Ydernummer { get; set; } = string.Empty;
    public string Cpr { get; set; } = string.Empty;
    public DateTime Oprettet { get; set; } = DateTime.Now;
    public bool Lukket { get; set; }
    public int? ApotekId { get; set; }
    public Apotek? Apotek { get; set; }
    public List<Ordination> Ordinationer { get; set; } = [];
}
