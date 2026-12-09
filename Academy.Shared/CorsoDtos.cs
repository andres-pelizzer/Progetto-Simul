using System.ComponentModel.DataAnnotations;

namespace Academy.Shared;

public class CorsoRequest
{
  [Required(ErrorMessage = "Il titolo è obbligatorio")]
  public string Titolo { get; set; } = "";

  public string Descrizione { get; set; } = "";

  [Required(ErrorMessage = "La categoria è obbligatoria")]
  public string Categoria { get; set; } = "";

  // Range con 0.01 come minimo = "maggiore di zero"
  [Range(0.01, 1000, ErrorMessage = "La durata deve essere maggiore di zero")]
  public double DurataOre { get; set; }

  public bool Obbligatorio { get; set; }
  public bool Attivo { get; set; } = true;
}

public class CorsoDto
{
  public int Id { get; set; }
  public string Titolo { get; set; } = "";
  public string Descrizione { get; set; } = "";
  public string Categoria { get; set; } = "";
  public double DurataOre { get; set; }
  public bool Obbligatorio { get; set; }
  public bool Attivo { get; set; }
}