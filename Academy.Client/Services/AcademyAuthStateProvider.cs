using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;
using Academy.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Academy.Client.Services;

public class AcademyAuthStateProvider(HttpClient http, IJSRuntime js) : AuthenticationStateProvider
{
  private const string Key = "academy.sessione";
  private LoginResponse? _sessione;
  private Task? _caricamento;

  public LoginResponse? Sessione => _sessione;

  public override async Task<AuthenticationState> GetAuthenticationStateAsync()
  {
    // Router e AuthorizeView chiamano questo metodo quasi insieme all'avvio.
    // Con un Task condiviso aspettano tutti la stessa lettura di localStorage,
    // altrimenti uno dei due vedrebbe "non autenticato" e ti rimanderebbe al login.
    await (_caricamento ??= CaricaAsync());
    return Stato();
  }

  private async Task CaricaAsync()
  {
    var json = await js.InvokeAsync<string?>("localStorage.getItem", Key);
    if (string.IsNullOrEmpty(json)) return;
    try { Imposta(JsonSerializer.Deserialize<LoginResponse>(json)); }
    catch (JsonException) { await js.InvokeVoidAsync("localStorage.removeItem", Key); }
  }

  // ritorna null se ok, altrimenti il messaggio d'errore da mostrare
  public async Task<string?> LoginAsync(LoginRequest req)
  {
    try
    {
      var resp = await http.PostAsJsonAsync("api/utenti/login", req);
      if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        return "Email o password non corrette";
      if (!resp.IsSuccessStatusCode)
        return "Dati non validi";

      var r = await resp.Content.ReadFromJsonAsync<LoginResponse>();
      Imposta(r);
      await js.InvokeVoidAsync("localStorage.setItem", Key, JsonSerializer.Serialize(r));
      NotifyAuthenticationStateChanged(Task.FromResult(Stato()));
      return null;
    }
    catch (HttpRequestException)
    {
      return "Server non raggiungibile. L'API è avviata?";
    }
  }

  public async Task LogoutAsync()
  {
    Imposta(null);
    await js.InvokeVoidAsync("localStorage.removeItem", Key);
    NotifyAuthenticationStateChanged(Task.FromResult(Stato()));
  }

  private void Imposta(LoginResponse? r)
  {
    _sessione = r;
    http.DefaultRequestHeaders.Authorization =
      r is null ? null : new AuthenticationHeaderValue("Bearer", r.Token);
  }

  public async Task<string?> RegisterAsync(RegisterRequest req)
  {
    try
    {
      var resp = await http.PostAsJsonAsync("api/utenti/register", req);
      if (resp.StatusCode == System.Net.HttpStatusCode.Conflict) return "Email già registrata";
      if (!resp.IsSuccessStatusCode) return "Dati non validi";
      return await LoginAsync(new LoginRequest { Email = req.Email, Password = req.Password });
    }
    catch (HttpRequestException)
    {
      return "Server non raggiungibile. L'API è avviata?";
    }
  }
  private AuthenticationState Stato()
  {
    // authenticationType valorizzato ("jwt") = IsAuthenticated true; senza, l'identità è anonima
    var identity = _sessione is null
      ? new ClaimsIdentity()
      : new ClaimsIdentity(
          [new Claim(ClaimTypes.Name, _sessione.NomeCompleto),
           new Claim(ClaimTypes.Role, _sessione.Ruolo.ToString())],
          "jwt");
    return new AuthenticationState(new ClaimsPrincipal(identity));
  }
}
