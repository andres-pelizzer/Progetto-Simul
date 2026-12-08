using System.ComponentModel.DataAnnotations;

namespace Academy.Shared;

public class LoginRequest
{
  [Required(ErrorMessage = "L'email è obbligatoria"), EmailAddress(ErrorMessage = "Email non valida")]
  public string Email { get; set; } = "";

  [Required(ErrorMessage = "La password è obbligatoria")]
  public string Password { get; set; } = "";
}

public class RegisterRequest
{
  [Required] public string Nome { get; set; } = "";
  [Required] public string Cognome { get; set; } = "";
  [Required, EmailAddress] public string Email { get; set; } = "";
  [Required, MinLength(8)] public string Password { get; set; } = "";
  [Required, EnumDataType(typeof(Ruolo))] public Ruolo? Ruolo { get; set; }
}

public class LoginResponse
{
  public string Token { get; set; } = "";
  public string NomeCompleto { get; set; } = "";
  public Ruolo Ruolo { get; set; }
}