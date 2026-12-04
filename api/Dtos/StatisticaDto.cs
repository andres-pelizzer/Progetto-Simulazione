namespace Api.Dtos;

public class StatisticaDto
{
  public int UtenteId { get; set; }
  public string Dipendente { get; set; } = "";
  public string Mese { get; set; } = "";        // "2026-10"
  public int GiorniApprovati { get; set; }
}