using Microsoft.EntityFrameworkCore;
using DataEntity.Entities;

namespace DataEntity
{
    // Třída zajišťuje komunikaci mezi aplikací a databází.
    public class StudioDbContext : DbContext
    {
        // Jednotlivé databázové tabulky.
        public DbSet<Sluzba> Sluzby { get; set; }
        public DbSet<Maser> Maseri { get; set; }
        public DbSet<Rezervace> Rezervace { get; set; }
        public DbSet<Zakaznik> Zakaznici { get; set; }

        // Nastavení připojení k databázi.
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;" +
                "Database=MasazniStudioDB2;" +
                "Trusted_Connection=True;");
        }

        // Nastavení vztahů a vlastností databázových tabulek.
        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Nastavení přesnosti peněžních částek
            // na dvě desetinná místa.
            modelBuilder.Entity<Sluzba>()
                .Property(s => s.Cena)
                .HasPrecision(12, 2);

            modelBuilder.Entity<Rezervace>()
                .Property(r => r.KonecnaCena)
                .HasPrecision(12, 2);

            // Jedna služba může mít více rezervací.
            modelBuilder.Entity<Rezervace>()
                .HasOne(r => r.Sluzba)
                .WithMany()
                .HasForeignKey(r => r.IdSluzby)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden masér může mít více rezervací.
            modelBuilder.Entity<Rezervace>()
                .HasOne(r => r.Maser)
                .WithMany()
                .HasForeignKey(r => r.IdMasera)
                .OnDelete(DeleteBehavior.Restrict);

            // Jeden zákazník může mít více rezervací.
            modelBuilder.Entity<Rezervace>()
                .HasOne(r => r.Zakaznik)
                .WithMany()
                .HasForeignKey(r => r.IdZakaznika)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}