using Microsoft.EntityFrameworkCore;
using MilitaryAirfieldApp.Models;

namespace MilitaryAirfieldApp.Data
{
    public partial class MilitaryAirfieldContext : DbContext
    {
        public MilitaryAirfieldContext() { }

        public MilitaryAirfieldContext(DbContextOptions<MilitaryAirfieldContext> options) : base(options) { }

        public virtual DbSet<Aircraft> Aircraft { get; set; }
        public virtual DbSet<Flight> Flights { get; set; }
        public virtual DbSet<Pilot> Pilots { get; set; }

        //  Строка подключения базы данных
        //если имя сервера .\SQLEXPRESS, строка подключения будет выглядеть так:
        //private static readonly string ConnectionString = @"Server=.\SQLEXPRESS;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
        //если используется LocalDB, то:
        //private static readonly string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=MilitaryAirfieldDb;Integrated Security=True;TrustServerCertificate=True;";
        private static readonly string ConnectionString = @"Server=DESKTOP-IH8RIDT\SQLEXPRESS;Database=MilitaryAirfield;Integrated Security=True;TrustServerCertificate=True;";

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(ConnectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pilot>(entity =>
            {
                entity.HasMany(d => d.Aircrafts).WithMany(p => p.Pilots).UsingEntity<Dictionary<string, object>>(
                    "PilotAircraft",
                    r => r.HasOne<Aircraft>().WithMany().HasForeignKey("AircraftId"),
                    l => l.HasOne<Pilot>().WithMany().HasForeignKey("PilotId"),
                    j =>
                    {
                        j.HasKey("PilotId", "AircraftId");
                        j.ToTable("PilotAircraft");
                    });
            });
        }

    }
}