using Academy.Api.Data;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/utenti")] // stesso prefisso di AuthController: ASP.NET lo permette, le route finali sono diverse
[Authorize(Roles = nameof(Ruolo.Referente))]
public class UtentiController(AcademyDbContext db) : ControllerBase
{
  [HttpGet("dipendenti")]
  public async Task<ActionResult<List<DipendenteDto>>> GetDipendenti() =>
    await db.Utenti
      .Where(u => u.Ruolo == Ruolo.Dipendente)
      .OrderBy(u => u.Cognome).ThenBy(u => u.Nome)
      .Select(u => new DipendenteDto { Id = u.Id, NomeCompleto = u.Nome + " " + u.Cognome, Email = u.Email })
      .ToListAsync();
}
