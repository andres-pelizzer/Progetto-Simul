using System.Net.Http.Json;
using System.Text.Json;
using Academy.Shared;

namespace Academy.Client.Services;

public class ApiService(HttpClient http)
{
  // ---------- assegnazioni ----------
  public Task<List<AssegnazioneDto>?> GetAssegnazioni(string query = "") =>
    http.GetFromJsonAsync<List<AssegnazioneDto>>($"api/assegnazioni-corsi{query}");

  public Task<AssegnazioneDto?> GetAssegnazione(int id) =>
    http.GetFromJsonAsync<AssegnazioneDto>($"api/assegnazioni-corsi/{id}");

  public async Task<string?> CreaAssegnazione(AssegnazioneCreateRequest r) =>
    await Esito(await http.PostAsJsonAsync("api/assegnazioni-corsi", r));

  public async Task<string?> ModificaAssegnazione(int id, AssegnazioneUpdateRequest r) =>
    await Esito(await http.PutAsJsonAsync($"api/assegnazioni-corsi/{id}", r));

  public async Task<string?> Annulla(int id) =>
    await Esito(await http.PutAsync($"api/assegnazioni-corsi/{id}/annulla", null));

  public async Task<string?> Completa(int id) =>
    await Esito(await http.PutAsync($"api/assegnazioni-corsi/{id}/completa", null));

  // ---------- corsi ----------
  public Task<List<CorsoDto>?> GetCorsi(string query = "") =>
    http.GetFromJsonAsync<List<CorsoDto>>($"api/corsi{query}");

  public async Task<string?> CreaCorso(CorsoRequest r) =>
    await Esito(await http.PostAsJsonAsync("api/corsi", r));

  public async Task<string?> ModificaCorso(int id, CorsoRequest r) =>
    await Esito(await http.PutAsJsonAsync($"api/corsi/{id}", r));

  public async Task<string?> DisattivaCorso(int id) =>
    await Esito(await http.PutAsync($"api/corsi/{id}/disattiva", null));

  public async Task<string?> EliminaCorso(int id) =>
    await Esito(await http.DeleteAsync($"api/corsi/{id}"));

  // ---------- dipendenti e statistiche ----------
  public Task<List<DipendenteDto>?> GetDipendenti() =>
    http.GetFromJsonAsync<List<DipendenteDto>>("api/utenti/dipendenti");

  public Task<List<StatisticaDto>?> GetStatistiche(string query = "") =>
    http.GetFromJsonAsync<List<StatisticaDto>>($"api/statistiche/academy{query}");

  public async Task<string?> RegistraUtente(RegisterRequest r) =>
await Esito(await http.PostAsJsonAsync("api/utenti/register", r));

  // ---------- utilità ----------
  // costruisce "?a=1&b=2" saltando i valori vuoti; le date vanno in formato yyyy-MM-dd
  public static string Query(params (string Chiave, object? Valore)[] p)
  {
    var parti = p
      .Where(x => x.Valore is not null && x.Valore.ToString() != "")
      .Select(x => $"{x.Chiave}={Uri.EscapeDataString(x.Valore is DateOnly d ? d.ToString("yyyy-MM-dd") : x.Valore!.ToString()!)}");
    var s = string.Join("&", parti);
    return s.Length > 0 ? "?" + s : "";
  }

  // null se ok, altrimenti il messaggio da mostrare
  private static async Task<string?> Esito(HttpResponseMessage resp) =>
    resp.IsSuccessStatusCode ? null : await LeggiMessaggio(resp);

  // l'API risponde { messaggio } per le regole di business e { errors } per le validazioni
  private static async Task<string> LeggiMessaggio(HttpResponseMessage resp)
  {
    try
    {
      using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
      var root = doc.RootElement;
      if (root.TryGetProperty("messaggio", out var m)) return m.GetString() ?? "Operazione non riuscita";
      if (root.TryGetProperty("errors", out var e))
        return string.Join(" ", e.EnumerateObject()
          .SelectMany(p => p.Value.EnumerateArray().Select(x => x.GetString())));
    }
    catch { /* corpo vuoto o non JSON: si usa il messaggio generico */ }

    return (int)resp.StatusCode switch
    {
      401 => "Sessione scaduta, accedi di nuovo",
      403 => "Operazione non consentita",
      var c => $"Errore {c}"
    };
  }
}
