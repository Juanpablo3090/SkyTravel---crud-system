using Microsoft.EntityFrameworkCore;
using SkyTravelApp.Models;

namespace SkyTravelApp.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<TicketHistory> TicketHistories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasIndex(f => f.Code).IsUnique();
            modelBuilder.Entity<Passenger>().HasIndex(p => p.DocumentNumber).IsUnique();
        }
    }
}
