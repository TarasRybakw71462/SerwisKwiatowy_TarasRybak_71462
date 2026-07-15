using Microsoft.EntityFrameworkCore;
using SerwisKwiatowy.Models;

namespace SerwisKwiatowy.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Klient> Klienci => Set<Klient>();
        public DbSet<Kwiat> Kwiaty => Set<Kwiat>();
        public DbSet<Zamowienie> Zamowienia => Set<Zamowienie>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Klient>()
                .HasMany(k => k.Zamowienia)
                .WithOne(z => z.Klient)
                .HasForeignKey(z => z.KlientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Kwiat>()
                .HasMany(k => k.Zamowienia)
                .WithOne(z => z.Kwiat)
                .HasForeignKey(z => z.KwiatId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Kwiat>()
                .Property(k => k.Cena)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Zamowienie>()
                .Property(z => z.CenaBrutto)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Zamowienie>()
                .Property(z => z.CenaPoRabacie)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Klient>().HasData(
                new Klient { Id = 1, Imie = "Anna", Nazwisko = "Kowalska", Email = "anna@example.com", Telefon = "500100200" },
                new Klient { Id = 2, Imie = "Jan", Nazwisko = "Nowak", Email = "jan@example.com", Telefon = "600300400" }
            );

            modelBuilder.Entity<Kwiat>().HasData(
                new Kwiat { Id = 1, Nazwa = "Roza", Kolor = "czerwony", Cena = 12.50m, IloscNaStanie = 30, Dostepny = true },
                new Kwiat { Id = 2, Nazwa = "Tulipan", Kolor = "zolty", Cena = 7.90m, IloscNaStanie = 50, Dostepny = true },
                new Kwiat { Id = 3, Nazwa = "Lilia", Kolor = "bialy", Cena = 15.00m, IloscNaStanie = 20, Dostepny = true },
                new Kwiat { Id = 4, Nazwa = "Storczyk", Kolor = "fioletowy", Cena = 45.00m, IloscNaStanie = 10, Dostepny = true }
            );
        }
    }
}
