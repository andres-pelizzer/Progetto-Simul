namespace Academy.Api.Models;

public class Corso
{
  public int Id { get; set; }
  public string Titolo { get; set; } = "";
  public string Descrizione { get; set; } = "";
  public string Categoria { get; set; } = "";
  public double DurataOre { get; set; }
  public bool Obbligatorio { get; set; }
  public bool Attivo { get; set; } = true;
}