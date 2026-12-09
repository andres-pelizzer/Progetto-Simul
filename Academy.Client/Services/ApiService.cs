using System.Net.Http.Json;
using Academy.Shared;

namespace Academy.Client.Services;

public class ApiService(HttpClient http)
{
  public Task<List<AssegnazioneDto>?> GetAssegnazioni(string query = "") =>
    http.GetFromJsonAsync<List<AssegnazioneDto>>($"api/assegnazioni-corsi{query}");

  public async Task<string?> Completa(int id)
  {
    var resp = await http.PutAsync($"api/assegnazioni-corsi/{id}/completa", null);
    return resp.IsSuccessStatusCode ? null : await LeggiMessaggio(resp);
  }

  // l'API risponde { messaggio = "..." } in caso di errore
  private static async Task<string> LeggiMessaggio(HttpResponseMessage resp)
  {
    try
    {
      var e = await resp.Content.ReadFromJsonAsync<ErroreApi>();
      return e?.Messaggio ?? "Operazione non riuscita";
    }
    catch { return $"Errore {(int)resp.StatusCode}"; }
  }

  private record ErroreApi(string? Messaggio);
}