namespace Client.Models;

public class StatisticaModel
{
  public int UtenteId { get; set; }
  public string Dipendente { get; set; } = "";
  public string Mese { get; set; } = "";
  public int GiorniApprovati { get; set; }
}