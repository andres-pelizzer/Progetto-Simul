namespace Academy.Shared;

public class StatisticaDto
{
  public string Mese { get; set; } = "";
  public string Categoria { get; set; } = "";
  public int NumeroAssegnazioni { get; set; }
  public int NumeroCompletamenti { get; set; }
  public double PercentualeCompletamento { get; set; }
}

public class DipendenteDto
{
  public int Id { get; set; }
  public string NomeCompleto { get; set; } = "";
  public string Email { get; set; } = "";
}
