# Academy aziendale

Frontend Blazor WebAssembly (Academy.Client) + API ASP.NET Core (Academy.Api) + SQLite. Condiviso: Academy.Shared.

## Avvio
1. `cd Academy.Api && dotnet run` -> API su http://localhost:5224 (Swagger: http://localhost:5224/swagger).
   Al primo avvio crea `academy.db` e inserisce i dati di test.
2. `cd Academy.Client && dotnet run` -> http://localhost:5289

Per rigenerare i dati di test: ferma l'API ed elimina `academy.db`.

## Credenziali di test (password per tutti: `Password123!`)
| Ruolo | Email |
|---|---|
| Referente Academy | anna.conti@azienda.it |
| Referente Academy | marco.moretti@azienda.it |
| Dipendente | mario.rossi@azienda.it |
| Dipendente | giulia.bianchi@azienda.it |
| Dipendente | luca.verdi@azienda.it |
| Dipendente | sara.neri@azienda.it |
| Dipendente | paolo.gallo@azienda.it |
| Dipendente | elena.ferrari@azienda.it |

## Test API (Swagger)
`POST /api/utenti/login` -> copia il token -> "Authorize" -> incolla il token.

## Casi utili
- Statistiche maggio 2026 / Sicurezza: 4 assegnati, 3 completati (75%).
- "Public speaking": corso non attivo con assegnazioni (non assegnabile, non eliminabile).
- "Inglese business": nessuna assegnazione (eliminabile).
- Luca Verdi ha corsi scaduti; Mario Rossi ha uno annullato.
