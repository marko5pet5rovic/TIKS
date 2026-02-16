using Microsoft.EntityFrameworkCore;
using ZaposleniAPI.Models;

namespace ZaposleniAPI.Data
{
    public class ZaposleniDbContext : DbContext
    {
        public ZaposleniDbContext(DbContextOptions<ZaposleniDbContext> options)
            : base(options)
        {
        }

        public DbSet<Zaposleni> Zaposleni { get; set; }
        public DbSet<Pozicija> Pozicije { get; set; }
        public DbSet<Plata> Plate { get; set; }
        public DbSet<Projekat> Projekti { get; set; }
        public DbSet<RadioNa> RadioNaVeze { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Zaposleni>(entity =>
            {
                entity.HasKey(e => e.Jmbg);
                entity.Property(e => e.Jmbg).HasMaxLength(13);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Pozicija>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Zaposleni)
                      .WithMany(z => z.Pozicije)
                      .HasForeignKey(e => e.ZaposleniJmbg)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Plata>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Iznos).HasColumnType("decimal(18,2)");
                entity.HasOne(e => e.Zaposleni)
                      .WithMany(z => z.Plate)
                      .HasForeignKey(e => e.ZaposleniJmbg)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Projekat>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Menadzer)
                      .WithMany(z => z.ProjektiKaoMenadzer)
                      .HasForeignKey(e => e.MenadzerJmbg)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<RadioNa>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasOne(e => e.Projekat)
                      .WithMany(p => p.RadioNaVeze)
                      .HasForeignKey(e => e.ProjekatId)
                      .OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.Pozicija)
                      .WithMany(p => p.RadioNaVeze)
                      .HasForeignKey(e => e.PozicijaId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            //  if (Database.IsInMemory())
            //    return;
            // Zaposleni
            modelBuilder.Entity<Zaposleni>().HasData(
                new Zaposleni { Jmbg = "1234567890123", Ime = "Marko", Prezime = "Marković", DatumRodjenja = new DateTime(1990, 5, 15), BrojTelefona = "+381 60 123 4567", Email = "marko.markovic@firma.rs" },
                new Zaposleni { Jmbg = "2345678901234", Ime = "Ana", Prezime = "Anić", DatumRodjenja = new DateTime(1988, 8, 22), BrojTelefona = "+381 61 234 5678", Email = "ana.anic@firma.rs" },
                new Zaposleni { Jmbg = "3456789012345", Ime = "Petar", Prezime = "Petrović", DatumRodjenja = new DateTime(1992, 3, 10), BrojTelefona = "+381 62 345 6789", Email = "petar.petrovic@firma.rs" }
            );

            modelBuilder.Entity<Pozicija>().HasData(
                new Pozicija { Id = 1, ZaposleniJmbg = "1234567890123", NazivPozicije = "Software Developer", DatumOd = new DateTime(2020, 1, 15) },
                new Pozicija { Id = 2, ZaposleniJmbg = "2345678901234", NazivPozicije = "Project Manager", DatumOd = new DateTime(2019, 6, 1) }
            );

            modelBuilder.Entity<Plata>().HasData(
                new Plata { Id = 1, ZaposleniJmbg = "1234567890123", Iznos = 85000, DatumIsplate = new DateTime(2025, 1, 15) },
                new Plata { Id = 2, ZaposleniJmbg = "2345678901234", Iznos = 120000, DatumIsplate = new DateTime(2025, 1, 15) }
            );

            modelBuilder.Entity<Projekat>().HasData(
                new Projekat { Id = 1, MenadzerJmbg = "2345678901234", DatumOd = new DateTime(2024, 1, 10) }
            );

            modelBuilder.Entity<RadioNa>().HasData(
                new RadioNa { Id = 1, ProjekatId = 1, PozicijaId = 1, Opis = "Backend development" }
            );
        }
    }
}
