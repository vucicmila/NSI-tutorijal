using Microsoft.EntityFrameworkCore;

namespace Models
{
    public class BibliotekaContext : DbContext
    {
        public DbSet<Autor> Autori { get; set; }

        public DbSet<Bibliotekar> Bibliotekari { get; set; }

        public DbSet<Clan> Clanovi { get; set; }

        public DbSet<Iznajmljivanje> Iznajmljivanja { get; set; }

        public DbSet<Knjiga> Knjige { get; set; }

        public DbSet<Primerak> Primerci { get; set; }

        public DbSet<Rezervacija> Rezervacije { get; set; }

        public DbSet<Zanr> Zanrovi { get; set; }

        public DbSet<BibliotekaInfo> BibliotekaInformacije { get; set; }

        public BibliotekaContext(DbContextOptions options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Primerak>()
                .HasIndex(p => p.InventarskiBroj)
                .IsUnique();

            modelBuilder.Entity<Knjiga>()
                .HasIndex(p => p.ISBN)
                .IsUnique();

            modelBuilder.Entity<Clan>()
                .HasIndex(p => p.BrojClanskeKarte)
                .IsUnique();

            modelBuilder.Entity<Zanr>()
                .HasIndex(p => p.Naziv)
                .IsUnique();

            modelBuilder.Entity<Autor>()
                .HasIndex(p => p.ImePrezime)
                .IsUnique();
            
            modelBuilder.Entity<Bibliotekar>()
                .HasIndex(p => p.JBR)
                .IsUnique();

            modelBuilder.Entity<Bibliotekar>()
                .HasIndex(p => p.JMBG)
                .IsUnique();
            
            modelBuilder.Entity<Bibliotekar>()
                .HasIndex(p => p.Email)
                .IsUnique();

            modelBuilder.Entity<Bibliotekar>()
                .HasIndex(p => p.Telefon)
                .IsUnique();

            modelBuilder.Entity<Clan>()
                .HasIndex(p => p.Email)
                .IsUnique();

            modelBuilder.Entity<Clan>()
                .HasIndex(p => p.Telefon)
                .IsUnique();

            modelBuilder.Entity<Primerak>()
                .Property(p => p.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Rezervacija>()
                .Property(r => r.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Rezervacija>()
                .HasOne(r => r.Knjiga)
                .WithMany(k => k.Rezervacije)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rezervacija>()
                .HasOne(r => r.Clan)
                .WithMany(c => c.Rezervacije)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rezervacija>()
                .HasOne(r => r.Primerak)
                .WithMany(p => p.Rezervacije)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Clan>()
                .Property(p => p.BesplatnaClanarina)
                .HasConversion<string>();
        }
    }
}