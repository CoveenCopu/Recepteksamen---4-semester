namespace DTO.Models;

public class ReceptDto
{
    public int Id { get; set; }
    public string Ydernummer { get; set; } = string.Empty;
    public string Cpr { get; set; } = string.Empty;
    public int? ApotekId { get; set; }
    public DateTime Oprettet { get; set; } = DateTime.Now;

    public bool Lukket { get; set; } = false;
    public List<OrdinationDto> Ordinationer { get; set; } = [];
}
