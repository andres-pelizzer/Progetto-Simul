using System.Security.Claims;
using Academy.Api.Data;
using Academy.Api.Models;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/assegnazioni-corsi")]
public class AssegnazioniController(AcademyDbContext db) : ControllerBase
{

  private int UtenteId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
  private bool IsReferente => User.IsInRole(nameof(Ruolo.Referente));
  private static DateOnly Oggi => DateOnly.FromDateTime(DateTime.Today);

  private static IQueryable<AssegnazioneDto> Proietta(IQueryable<AssegnazioneCorso> q) =>
    q.Select(a => new AssegnazioneDto
    {
      Id = a.Id,
      CorsoId = a.CorsoId,
      CorsoTitolo = a.Corso.Titolo,
      Categoria = a.Corso.Categoria,
      DurataOre = a.Corso.DurataOre,
      DipendenteId = a.DipendenteId,
      DipendenteNome = a.Dipendente.Nome + " " + a.Dipendente.Cognome,
      DataAssegnazione = a.DataAssegnazione,
      DataScadenza = a.DataScadenza,
      Stato = a.Stato,
      DataCompletamento = a.DataCompletamento
    });

  private async Task AggiornaScadute()
  {
    var oggi = Oggi;
    await db.Assegnazioni
      .Where(a => a.Stato == StatoAssegnazione.Assegnato && a.DataScadenza < oggi)
      .ExecuteUpdateAsync(s => s.SetProperty(a => a.Stato, StatoAssegnazione.Scaduto));
  }

  [HttpGet]
  public async Task<ActionResult<List<AssegnazioneDto>>> GetAll(
    StatoAssegnazione? stato, string? categoria, int? corsoId, int? dipendenteId,
    DateOnly? scadenzaDa, DateOnly? scadenzaA)
  {
    await AggiornaScadute();
    var q = db.Assegnazioni.AsQueryable();

    // regola di sicurezza chiave: il dipendente è forzato sui propri dati,
    // il parametro dipendenteId viene ignorato per lui
    if (!IsReferente) q = q.Where(a => a.DipendenteId == UtenteId);
    else if (dipendenteId is not null) q = q.Where(a => a.DipendenteId == dipendenteId);

    if (stato is not null) q = q.Where(a => a.Stato == stato);
    if (!string.IsNullOrWhiteSpace(categoria)) q = q.Where(a => a.Corso.Categoria == categoria);
    if (corsoId is not null) q = q.Where(a => a.CorsoId == corsoId);
    if (scadenzaDa is not null) q = q.Where(a => a.DataScadenza >= scadenzaDa);
    if (scadenzaA is not null) q = q.Where(a => a.DataScadenza <= scadenzaA);

    return await Proietta(q).OrderBy(a => a.DataScadenza).ToListAsync();
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<AssegnazioneDto>> Get(int id)
  {
    await AggiornaScadute();
    var dto = await Proietta(db.Assegnazioni.Where(a => a.Id == id)).SingleOrDefaultAsync();
    if (dto is null) return NotFound();
    if (!IsReferente && dto.DipendenteId != UtenteId) return Forbid();
    return dto;
  }

  [Authorize(Roles = nameof(Ruolo.Referente))]
  [HttpPost]
  public async Task<ActionResult<AssegnazioneDto>> Crea(AssegnazioneCreateRequest req)
  {
    var corso = await db.Corsi.FindAsync(req.CorsoId);
    if (corso is null) return BadRequest(new { messaggio = "Corso inesistente" });
    if (!corso.Attivo) return BadRequest(new { messaggio = "Il corso non è attivo e non può essere assegnato" });

    var dip = await db.Utenti.FindAsync(req.DipendenteId);
    if (dip is null || dip.Ruolo != Ruolo.Dipendente)
      return BadRequest(new { messaggio = "Dipendente inesistente" });

    if (await db.Assegnazioni.AnyAsync(a => a.CorsoId == req.CorsoId
        && a.DipendenteId == req.DipendenteId && a.Stato == StatoAssegnazione.Assegnato))
      return Conflict(new { messaggio = "Il dipendente ha già questo corso in corso di svolgimento" });

    var a = new AssegnazioneCorso
    {
      CorsoId = req.CorsoId,
      DipendenteId = req.DipendenteId,
      DataAssegnazione = req.DataAssegnazione,
      DataScadenza = req.DataScadenza,
      Stato = StatoAssegnazione.Assegnato
    };
    db.Assegnazioni.Add(a);
    await db.SaveChangesAsync();

    var dto = await Proietta(db.Assegnazioni.Where(x => x.Id == a.Id)).SingleAsync();
    return CreatedAtAction(nameof(Get), new { id = a.Id }, dto);
  }

  [Authorize(Roles = nameof(Ruolo.Referente))]
  [HttpPut("{id:int}")]
  public async Task<IActionResult> Modifica(int id, AssegnazioneUpdateRequest req)
  {
    var a = await db.Assegnazioni.FindAsync(id);
    if (a is null) return NotFound();

    if (req.DataScadenza < a.DataAssegnazione)
      return BadRequest(new { messaggio = "La scadenza non può essere precedente alla data di assegnazione" });

    if (req.Stato == StatoAssegnazione.Completato)
    {
      var d = req.DataCompletamento ?? Oggi;
      if (d < a.DataAssegnazione)
        return BadRequest(new { messaggio = "Il completamento non può essere precedente all'assegnazione" });
      a.DataCompletamento = d;
    }
    else a.DataCompletamento = null; // coerenza: la data esiste solo se Completato

    a.DataScadenza = req.DataScadenza;
    a.Stato = req.Stato;
    await db.SaveChangesAsync();
    return NoContent();
  }

  [Authorize(Roles = nameof(Ruolo.Referente))]
  [HttpPut("{id:int}/annulla")]
  public async Task<IActionResult> Annulla(int id)
  {
    var a = await db.Assegnazioni.FindAsync(id);
    if (a is null) return NotFound();
    if (a.Stato == StatoAssegnazione.Completato)
      return Conflict(new { messaggio = "Un'assegnazione completata non può essere annullata" });

    a.Stato = StatoAssegnazione.Annullato;
    await db.SaveChangesAsync();
    return NoContent();
  }

  [Authorize(Roles = nameof(Ruolo.Dipendente))]
  [HttpPut("{id:int}/completa")]
  public async Task<IActionResult> Completa(int id)
  {
    var a = await db.Assegnazioni.FindAsync(id);
    if (a is null) return NotFound();
    if (a.DipendenteId != UtenteId) return Forbid(); // solo i propri corsi

    if (a.Stato is StatoAssegnazione.Completato or StatoAssegnazione.Annullato)
      return Conflict(new { messaggio = $"Assegnazione già {a.Stato.ToString().ToLower()}" });
    if (Oggi < a.DataAssegnazione)
      return BadRequest(new { messaggio = "Il corso non è ancora iniziato" });

    // si può completare anche da Scaduto (completamento in ritardo)
    a.Stato = StatoAssegnazione.Completato;
    a.DataCompletamento = Oggi;
    await db.SaveChangesAsync();
    return NoContent();
  }
}