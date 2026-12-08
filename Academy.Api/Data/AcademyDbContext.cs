using Academy.Shared;
using Academy.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace Academy.Api.Data;

public class AcademyDbContext(DbContextOptions<AcademyDbContext> options) : DbContext(options)
{
  public DbSet<Utente> Utenti => Set<Utente>();
  public DbSet<Corso> Corsi => Set<Corso>();
  public DbSet<AssegnazioneCorso> Assegnazioni => Set<AssegnazioneCorso>();

  protected override void OnModelCreating(ModelBuilder b)
  {
    b.Entity<Utente>().HasIndex(u => u.Email).IsUnique();
    b.Entity<Utente>().Property(u => u.Ruolo).HasConversion<string>();
    b.Entity<AssegnazioneCorso>().Property(a => a.Stato).HasConversion<string>();

    b.Entity<AssegnazioneCorso>()
        .HasOne(a => a.Corso).WithMany()
        .HasForeignKey(a => a.CorsoId)
        .OnDelete(DeleteBehavior.Restrict);

    b.Entity<AssegnazioneCorso>()
        .HasOne(a => a.Dipendente).WithMany()
        .HasForeignKey(a => a.DipendenteId)
        .OnDelete(DeleteBehavior.Restrict);
  }
}
