using Academy.Shared;

namespace Academy.Api.Models;

public class AssegnazioneCorso
{
  public int Id { get; set; }
  public int CorsoId { get; set; }
  public Corso Corso { get; set; } = null!;
  public int DipendenteId { get; set; }
  public Utente Dipendente { get; set; } = null!;
  public DateOnly DataAssegnazione { get; set; }
  public DateOnly DataScadenza { get; set; }
  public StatoAssegnazione Stato { get; set; } = StatoAssegnazione.Assegnato;
  public DateOnly? DataCompletamento { get; set; }
}