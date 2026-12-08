using Academy.Api.Models;
using Academy.Shared;

namespace Academy.Api.Data;

public static class DbSeeder
{
  public static void Seed(AcademyDbContext db)
  {
    db.Database.EnsureCreated();
    if (db.Utenti.Any()) return; // già popolato, non duplicare

    // un solo hash calcolato, BCrypt è lento di proposito
    var hash = BCrypt.Net.BCrypt.HashPassword("Password123!");

    Utente U(string nome, string cognome, string email, Ruolo ruolo) =>
      new() { Nome = nome, Cognome = cognome, Email = email, PasswordHash = hash, Ruolo = ruolo };

    var anna = U("Anna", "Conti", "anna.conti@azienda.it", Ruolo.Referente);
    var marco = U("Marco", "Moretti", "marco.moretti@azienda.it", Ruolo.Referente);
    var mario = U("Mario", "Rossi", "mario.rossi@azienda.it", Ruolo.Dipendente);
    var giulia = U("Giulia", "Bianchi", "giulia.bianchi@azienda.it", Ruolo.Dipendente);
    var luca = U("Luca", "Verdi", "luca.verdi@azienda.it", Ruolo.Dipendente);
    var sara = U("Sara", "Neri", "sara.neri@azienda.it", Ruolo.Dipendente);
    var paolo = U("Paolo", "Gallo", "paolo.gallo@azienda.it", Ruolo.Dipendente);
    var elena = U("Elena", "Ferrari", "elena.ferrari@azienda.it", Ruolo.Dipendente);
    db.Utenti.AddRange(anna, marco, mario, giulia, luca, sara, paolo, elena);

    Corso C(string titolo, string desc, string cat, double ore, bool obbl, bool attivo = true) =>
      new() { Titolo = titolo, Descrizione = desc, Categoria = cat, DurataOre = ore, Obbligatorio = obbl, Attivo = attivo };

    var c1 = C("Sicurezza sul lavoro - base", "Formazione generale D.Lgs. 81/08", "Sicurezza", 4, true);
    var c2 = C("Antincendio", "Gestione emergenze e uso estintori", "Sicurezza", 8, true);
    var c3 = C("Primo soccorso", "Procedure di primo intervento", "Sicurezza", 12, true);
    var c4 = C("GDPR e privacy", "Trattamento dei dati personali", "Compliance", 3, true);
    var c5 = C("Codice etico aziendale", "Valori e regole di condotta", "Compliance", 2, true);
    var c6 = C("Excel avanzato", "Tabelle pivot e formule", "Informatica", 6, false);
    var c7 = C("Cybersecurity awareness", "Phishing e buone pratiche", "Informatica", 2.5, true);
    var c8 = C("Comunicazione efficace", "Tecniche di comunicazione in team", "Soft Skills", 5, false);
    var c9 = C("Public speaking", "Parlare in pubblico", "Soft Skills", 4, false, attivo: false); // non attivo ma con assegnazioni
    var c10 = C("Inglese business", "Inglese per il lavoro", "Lingue", 20, false);             // nessuna assegnazione: eliminabile
    db.Corsi.AddRange(c1, c2, c3, c4, c5, c6, c7, c8, c9, c10);

    db.SaveChanges(); // genera gli Id

    AssegnazioneCorso A(Utente u, Corso c, string assegn, string scad, StatoAssegnazione s, string? compl = null) =>
      new()
      {
        Dipendente = u,
        Corso = c,
        DataAssegnazione = DateOnly.Parse(assegn),
        DataScadenza = DateOnly.Parse(scad),
        Stato = s,
        DataCompletamento = compl is null ? null : DateOnly.Parse(compl)
      };

    const StatoAssegnazione Ass = StatoAssegnazione.Assegnato, Com = StatoAssegnazione.Completato,
                            Sca = StatoAssegnazione.Scaduto, Ann = StatoAssegnazione.Annullato;

    db.Assegnazioni.AddRange(
      // maggio 2026 (esempio della traccia: mese=2026-05, categoria=Sicurezza)
      A(mario, c1, "2026-05-04", "2026-05-31", Com, "2026-05-20"),
      A(giulia, c1, "2026-05-04", "2026-05-31", Com, "2026-05-25"),
      A(luca, c1, "2026-05-04", "2026-05-31", Sca),
      A(sara, c1, "2026-05-04", "2026-05-31", Com, "2026-05-12"),
      // settembre
      A(mario, c2, "2026-09-07", "2026-10-07", Com, "2026-09-28"),
      A(giulia, c2, "2026-09-07", "2026-10-07", Com, "2026-10-02"),
      A(luca, c2, "2026-09-07", "2026-10-07", Sca),
      A(paolo, c4, "2026-09-14", "2026-10-14", Com, "2026-10-01"),
      A(elena, c4, "2026-09-14", "2026-10-14", Com, "2026-09-30"),
      A(sara, c6, "2026-09-14", "2026-11-14", Com, "2026-10-20"),
      // ottobre
      A(mario, c4, "2026-10-05", "2026-11-05", Com, "2026-10-30"),
      A(luca, c4, "2026-10-05", "2026-11-05", Sca),
      A(giulia, c7, "2026-10-12", "2026-11-12", Com, "2026-11-03"),
      A(paolo, c7, "2026-10-12", "2026-11-12", Sca),
      A(elena, c8, "2026-10-19", "2026-12-19", Ass),
      A(sara, c9, "2026-10-19", "2026-11-30", Com, "2026-11-15"),
      A(mario, c9, "2026-10-19", "2026-11-30", Ann),
      // novembre
      A(mario, c3, "2026-11-02", "2027-01-15", Ass),
      A(giulia, c3, "2026-11-02", "2027-01-15", Ass),
      A(luca, c5, "2026-11-09", "2026-12-09", Ass),
      A(paolo, c5, "2026-11-09", "2026-12-09", Com, "2026-11-20"),
      A(elena, c6, "2026-11-16", "2027-01-31", Ass),
      // dicembre
      A(sara, c7, "2026-12-01", "2027-01-15", Ass),
      A(luca, c8, "2026-12-01", "2027-02-01", Ann),
      A(mario, c6, "2026-12-03", "2027-01-31", Ass)
    );

    db.SaveChanges();
  }
}