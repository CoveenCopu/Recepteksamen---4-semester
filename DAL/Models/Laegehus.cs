namespace DAL.Models;

public class Laegehus
{
    public string Ydernummer { get; set; } = string.Empty;
    public string Navn { get; set; } = string.Empty;
    public List<Recept> Recepter { get; set; } = [];
}
