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
  [Required(ErrorMessage = "Il nome è obbligatorio")] public string Nome { get; set; } = "";
  [Required(ErrorMessage = "Il cognome è obbligatorio")] public string Cognome { get; set; } = "";
  [Required(ErrorMessage = "L'email è obbligatoria"), EmailAddress(ErrorMessage = "Email non valida")]
  public string Email { get; set; } = "";
  [Required(ErrorMessage = "La password è obbligatoria"), MinLength(8, ErrorMessage = "Almeno 8 caratteri")]
  public string Password { get; set; } = "";
  [EnumDataType(typeof(Ruolo), ErrorMessage = "Ruolo non valido")]
  public Ruolo? Ruolo { get; set; }
}

public class LoginResponse
{
  public string Token { get; set; } = "";
  public string NomeCompleto { get; set; } = "";
  public Ruolo Ruolo { get; set; }
}