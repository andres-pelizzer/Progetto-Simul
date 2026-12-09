using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Academy.Api.Data;
using Academy.Api.Models;
using Academy.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Academy.Api.Controllers;

[ApiController]
[Route("api/utenti")]
public class AuthController(AcademyDbContext db, IConfiguration config) : ControllerBase
{
  [AllowAnonymous]
  [HttpPost("login")]
  public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
  {
    var email = req.Email.Trim().ToLowerInvariant();
    var utente = await db.Utenti.SingleOrDefaultAsync(u => u.Email == email);

    // stesso messaggio nei due casi: non rivela quali email esistono
    if (utente is null || !BCrypt.Net.BCrypt.Verify(req.Password, utente.PasswordHash))
      return Unauthorized(new { messaggio = "Email o password non corrette" });

    return new LoginResponse
    {
      Token = CreaToken(utente),
      NomeCompleto = $"{utente.Nome} {utente.Cognome}",
      Ruolo = utente.Ruolo
    };
  }

  [Authorize(Roles = nameof(Ruolo.Referente))]
  [AllowAnonymous]
  [HttpPost("register")]
  public async Task<IActionResult> Register(RegisterRequest req)
  {
    var email = req.Email.Trim().ToLowerInvariant();
    if (await db.Utenti.AnyAsync(u => u.Email == email))
      return Conflict(new { messaggio = "Email già registrata" });


    var ruolo = User.IsInRole(nameof(Ruolo.Referente))
      ? req.Ruolo ?? Ruolo.Dipendente
      : Ruolo.Dipendente;

    var utente = new Utente
    {
      Nome = req.Nome.Trim(),
      Cognome = req.Cognome.Trim(),
      Email = email,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(req.Password),
      Ruolo = ruolo
    };
    db.Utenti.Add(utente);
    await db.SaveChangesAsync();

    return StatusCode(StatusCodes.Status201Created, new { utente.Id, utente.Email });
  }


  private string CreaToken(Utente u)
  {
    var claims = new[]
    {
      new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
      new Claim(ClaimTypes.Role, u.Ruolo.ToString())
    };
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
    var token = new JwtSecurityToken(
      issuer: config["Jwt:Issuer"],
      audience: config["Jwt:Audience"],
      claims: claims,
      expires: DateTime.UtcNow.AddHours(8),
      signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}
