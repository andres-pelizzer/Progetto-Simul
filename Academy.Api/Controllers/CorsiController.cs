using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Academy.Api.Data;
using Academy.Api.Models;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace Academy.Api.Controllers;

[ApiController]
[Route("api/corsi")]
public class CorsiController(AcademyDbContext db, IConfiguration config) : ControllerBase
{

  [HttpGet]

  public async Task<ActionResult<List<Corso>>> GetCorsi()
  {
    var corsi = await db.Corsi.ToListAsync();
    return Ok(corsi);
  }


  [HttpPost]

  public async Task<ActionResult> AddCorso(Corso corso)
  {
    if (corso.DurataOre < 0)
    {
      return BadRequest("Il corso deve essere almeno di un ora");

    }
    await db.Corsi.AddAsync(corso);
    await db.SaveChangesAsync();
    return Ok();

  }








}
