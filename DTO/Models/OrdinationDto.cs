namespace DTO.Models;

public class OrdinationDto
{
    public int Id { get; set; }
    public string Laegemiddel { get; set; } = string.Empty;
    public string Dosis { get; set; } = string.Empty;
    public int AntalUdleveringer { get; set; }
    public int ForetagneUdleveringer { get; set; }
    public int ReceptId { get; set; }

}