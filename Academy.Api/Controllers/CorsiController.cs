using Academy.Api.Data;
using Academy.Api.Models;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/corsi")]
[Authorize(Roles = nameof(Ruolo.Referente))] // vale per TUTTI gli endpoint di questa classe
public class CorsiController(AcademyDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<List<Corso>>> GetCorsi(string? categoria, bool? attivo)
  {
    var q = db.Corsi.AsQueryable();
    if (!string.IsNullOrWhiteSpace(categoria)) q = q.Where(c => c.Categoria == categoria);
    if (attivo is not null) q = q.Where(c => c.Attivo == attivo);
    return await q.OrderBy(c => c.Titolo).ToListAsync();
  }

  [HttpGet("{id:int}")]
  public async Task<ActionResult<Corso>> GetCorso(int id)
  {
    var corso = await db.Corsi.FindAsync(id);
    return corso is null ? NotFound() : corso;
  }

  [HttpPost]
  public async Task<ActionResult<Corso>> AddCorso(CorsoRequest req)
  {
    var corso = new Corso();
    Applica(corso, req);
    db.Corsi.Add(corso);
    await db.SaveChangesAsync();
    return CreatedAtAction(nameof(GetCorso), new { id = corso.Id }, corso);
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<Corso>> UpdateCorso(int id, CorsoRequest req)
  {
    var corso = await db.Corsi.FindAsync(id);
    if (corso is null) return NotFound();
    Applica(corso, req);
    await db.SaveChangesAsync();
    return corso;
  }

  [HttpPut("{id:int}/disattiva")]
  public async Task<IActionResult> Disattiva(int id)
  {
    var corso = await db.Corsi.FindAsync(id);
    if (corso is null) return NotFound();
    corso.Attivo = false;
    await db.SaveChangesAsync();
    return NoContent();
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> Delete(int id)
  {
    var corso = await db.Corsi.FindAsync(id);
    if (corso is null) return NotFound();

    // regola della traccia: niente eliminazione se ci sono assegnazioni
    if (await db.Assegnazioni.AnyAsync(a => a.CorsoId == id))
      return Conflict(new { messaggio = "Il corso ha assegnazioni collegate: disattivalo invece di eliminarlo" });

    db.Corsi.Remove(corso);
    await db.SaveChangesAsync();
    return NoContent();
  }

  // copia i campi dal DTO all'entità; Trim evita titoli di soli spazi
  private static void Applica(Corso c, CorsoRequest r)
  {
    c.Titolo = r.Titolo.Trim();
    c.Descrizione = r.Descrizione.Trim();
    c.Categoria = r.Categoria.Trim();
    c.DurataOre = r.DurataOre;
    c.Obbligatorio = r.Obbligatorio;
    c.Attivo = r.Attivo;
  }
}