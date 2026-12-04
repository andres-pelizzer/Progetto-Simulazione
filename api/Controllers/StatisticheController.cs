using Api.Data;
using Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers;

// GET /api/statistiche?utenteId=3&mese=2026-10   (entrambi i filtri opzionali)
// Solo Responsabile. Giorni di calendario delle richieste APPROVATE, per dipendente e mese.
// Una richiesta a cavallo di due mesi viene spezzata: ogni mese conta solo i suoi giorni.
[ApiController]
[Authorize(Roles = "Responsabile")]
[Route("api/[controller]")]
public class StatisticheController : ControllerBase
{
  private readonly AppDbContext _context;
  public StatisticheController(AppDbContext context) => _context = context;

  [HttpGet]
  public async Task<ActionResult<List<StatisticaDto>>> GetStatistiche(int? utenteId, string? mese)
  {
    var query = _context.RichiestePermessos.Where(r => r.Stato == "Approvato");

    if (utenteId != null)
      query = query.Where(r => r.UtenteId == utenteId);

    if (mese != null)
    {
      // "2026-10" -> primo giorno del mese; rifiuta formati diversi
      if (!DateOnly.TryParseExact(mese + "-01", "yyyy-MM-dd", out var primo))
        return BadRequest("Mese non valido: usa il formato yyyy-MM.");

      var ultimo = primo.AddMonths(1).AddDays(-1);
      mese = primo.ToString("yyyy-MM");

      // Solo le richieste che si sovrappongono al mese (anche solo di un giorno)
      query = query.Where(r => r.DataInizio <= ultimo && r.DataFine >= primo);
    }

    var approvate = await query.Select(r => new
    {
      r.UtenteId,
      Dipendente = r.Utente.Nome + " " + r.Utente.Cognome,
      r.DataInizio,
      r.DataFine
    }).ToListAsync();

    // La divisione per mese si fa in memoria: giorno per giorno, +1 al mese a cui appartiene
    var conteggi = new Dictionary<(int UtenteId, string Dipendente, string Mese), int>();
    foreach (var r in approvate)
    {
      for (var g = r.DataInizio; g <= r.DataFine; g = g.AddDays(1))
      {
        var m = g.ToString("yyyy-MM");
        if (mese != null && m != mese) continue;   // giorni di altri mesi
        var chiave = (r.UtenteId, r.Dipendente, m);
        conteggi[chiave] = conteggi.GetValueOrDefault(chiave) + 1;
      }
    }

    var risultato = conteggi
        .Select(c => new StatisticaDto
        {
          UtenteId = c.Key.UtenteId,
          Dipendente = c.Key.Dipendente,
          Mese = c.Key.Mese,
          GiorniApprovati = c.Value
        })
        .OrderBy(s => s.Mese).ThenBy(s => s.Dipendente)
        .ToList();

    return Ok(risultato);
  }
}
