using FinalProjectFlightManagement.Modules.Model;
using Microsoft.EntityFrameworkCore;

namespace FinalProjectFlightManagement.Infrastructure.Data
{
    public class FLightContext : DbContext
    {
        public FLightContext(DbContextOptions<FLightContext> dbContextOptions) : base(dbContextOptions) { }

        public DbSet<User>      Users      { get; set; }
        public DbSet<Flight>    Flights    { get; set; }
        public DbSet<AirLine>   Airlines   { get; set; }
        public DbSet<Airport>   Airports   { get; set; }
        public DbSet<Booking>   Bookings   { get; set; }
        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Ticket>    Tickets    { get; set; }
        public DbSet<Seat>      Seats      { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserEmail).IsUnique();

            modelBuilder.Entity<User>()
                .HasMany(u => u.Bookings)
                .WithOne(b => b.User)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasIndex(f => f.FlightNumber).IsUnique();

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.SourceAirport)
                .WithMany(a => a.DepartingFlights)
                .HasForeignKey(f => f.SourceAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.DestinationAirport)
                .WithMany(a => a.ArrivingFlights)
                .HasForeignKey(f => f.DestinationAirportId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Flight>()
                .HasOne(f => f.Airline)
                .WithMany(a => a.Flights)
                .HasForeignKey(f => f.AirlineId);

            modelBuilder.Entity<Seat>()
                .HasIndex(s => new { s.FlightId, s.SeatNumber }).IsUnique();

            modelBuilder.Entity<Seat>()
                .Property(s => s.Price)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Flight)
                .WithMany(f => f.Seats)
                .HasForeignKey(s => s.FlightId);

            modelBuilder.Entity<Ticket>()
                .Property(t => t.Fare)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Passenger)
                .WithMany(p => p.Ticket)
                .HasForeignKey(t => t.PassengerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Seat)
                .WithOne(s => s.Ticket)
                .HasForeignKey<Ticket>(t => t.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalFare)
                .HasColumnType("decimal(18,2)");
        }
    }
}