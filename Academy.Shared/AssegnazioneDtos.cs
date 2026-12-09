using System.ComponentModel.DataAnnotations;

namespace Academy.Shared;

public class AssegnazioneCreateRequest : IValidatableObject
{
  [Range(1, int.MaxValue, ErrorMessage = "Il corso è obbligatorio")]
  public int CorsoId { get; set; }

  [Range(1, int.MaxValue, ErrorMessage = "Il dipendente è obbligatorio")]
  public int DipendenteId { get; set; }

  public DateOnly DataAssegnazione { get; set; } = DateOnly.FromDateTime(DateTime.Today);
  public DateOnly DataScadenza { get; set; }

  // validazione che coinvolge due campi: non si fa con un attributo singolo
  public IEnumerable<ValidationResult> Validate(ValidationContext ctx)
{
  var errori = new List<ValidationResult>();

  if (DataScadenza < DataAssegnazione)
  {
    errori.Add(new ValidationResult(
      "La data di scadenza non può essere precedente alla data di assegnazione",
      [nameof(DataScadenza)]));
  }

  

  return errori;
}
}

public class AssegnazioneUpdateRequest
{
  public DateOnly DataScadenza { get; set; }

  // EnumDataType blocca anche i numeri fuori range (es. 99), che il JSON converter lascerebbe passare
  [EnumDataType(typeof(StatoAssegnazione), ErrorMessage = "Stato non valido")]
  public StatoAssegnazione Stato { get; set; }

  public DateOnly? DataCompletamento { get; set; }
}

public class AssegnazioneDto
{
  public int Id { get; set; }
  public int CorsoId { get; set; }
  public string CorsoTitolo { get; set; } = "";
  public string Categoria { get; set; } = "";
  public double DurataOre { get; set; }
  public int DipendenteId { get; set; }
  public string DipendenteNome { get; set; } = "";
  public DateOnly DataAssegnazione { get; set; }
  public DateOnly DataScadenza { get; set; }
  public StatoAssegnazione Stato { get; set; }
  public DateOnly? DataCompletamento { get; set; }
}
