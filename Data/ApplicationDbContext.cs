using KarnelTravelGuide.Models;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Data
{
    /// <summary>
    /// Entity Framework Core database context for Karnel Travel Guide (SQL Server).
    /// Maps all domain tables for destinations, transport, hospitality, packages, orders, feedback, and admins.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TouristSpot> TouristSpots => Set<TouristSpot>();
        public DbSet<TravelOption> TravelOptions => Set<TravelOption>();
        public DbSet<Hotel> Hotels => Set<Hotel>();
        public DbSet<Restaurant> Restaurants => Set<Restaurant>();
        public DbSet<Resort> Resorts => Set<Resort>();
        public DbSet<TravelPackage> TravelPackages => Set<TravelPackage>();
        public DbSet<BookingOrder> BookingOrders => Set<BookingOrder>();
        public DbSet<CustomerFeedback> CustomerFeedbacks => Set<CustomerFeedback>();
        public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

        /// <summary>
        /// Configures unique indexes and relational precision constraints on database creation.
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure order references and admin usernames are unique in SQL Server.
            modelBuilder.Entity<BookingOrder>()
                .HasIndex(o => o.OrderReference)
                .IsUnique();

            modelBuilder.Entity<AdminUser>()
                .HasIndex(u => u.Username)
                .IsUnique();
        }
    }
}
