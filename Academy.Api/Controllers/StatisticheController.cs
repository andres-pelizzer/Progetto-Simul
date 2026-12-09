using System.Globalization;
using Academy.Api.Data;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/statistiche")]
[Authorize(Roles = nameof(Ruolo.Referente))] // statistiche solo ai referenti, a livello di classe
public class StatisticheController(AcademyDbContext db) : ControllerBase
{
  [HttpGet("academy")]
  public async Task<ActionResult<List<StatisticaDto>>> Academy(
    string? mese, string? categoria, int? dipendenteId, DateOnly? da, DateOnly? a)
  {
    var q = db.Assegnazioni.Where(x => x.Stato != StatoAssegnazione.Annullato);

    // "mese" è una scorciatoia per un periodo: dal 1° all'ultimo giorno del mese
    if (!string.IsNullOrWhiteSpace(mese))
    {
      if (!DateOnly.TryParseExact(mese + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var inizio))
        return BadRequest(new { messaggio = "Formato mese non valido, usa yyyy-MM (es. 2026-05)" });
      da = inizio;
      a = inizio.AddMonths(1).AddDays(-1);
    }

    if (da is not null) q = q.Where(x => x.DataAssegnazione >= da);
    if (a is not null) q = q.Where(x => x.DataAssegnazione <= a);
    if (!string.IsNullOrWhiteSpace(categoria)) q = q.Where(x => x.Corso.Categoria == categoria);
    if (dipendenteId is not null) q = q.Where(x => x.DipendenteId == dipendenteId);

    // aggregazione in SQL
    var righe = await q
      .GroupBy(x => new { x.DataAssegnazione.Year, x.DataAssegnazione.Month, x.Corso.Categoria })
      .Select(g => new
      {
        g.Key.Year,
        g.Key.Month,
        g.Key.Categoria,
        Assegnate = g.Count(),
        Completate = g.Count(x => x.Stato == StatoAssegnazione.Completato)
      })
      .ToListAsync();

    // formattazione in memoria
    return righe
      .OrderBy(r => r.Year).ThenBy(r => r.Month).ThenBy(r => r.Categoria)
      .Select(r => new StatisticaDto
      {
        Mese = $"{r.Year:0000}-{r.Month:00}",
        Categoria = r.Categoria,
        NumeroAssegnazioni = r.Assegnate,
        NumeroCompletamenti = r.Completate,
        PercentualeCompletamento = Math.Round(r.Completate * 100.0 / r.Assegnate, 2)
      })
      .ToList();
  }
}
