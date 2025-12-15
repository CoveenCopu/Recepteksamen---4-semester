namespace DAL.Models;

public class Apotek
{
    public int Id { get; set; }
    public string Navn { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public List<Recept> Recepter { get; set; } = [];
}
