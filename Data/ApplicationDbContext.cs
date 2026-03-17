using Microsoft.EntityFrameworkCore;
using EventEase.Models;

namespace EventEase.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Venue> Venues { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed placeholder data for Venues
            modelBuilder.Entity<Venue>().HasData(
                new Venue
                {
                    VenueId = 1,
                    VenueName = "Grand Hall",
                    Location = "123 Main Street, Johannesburg",
                    Capacity = 500,
                    ImageUrl = "https://placehold.co/600x400?text=Grand+Hall"
                },
                new Venue
                {
                    VenueId = 2,
                    VenueName = "Sunset Pavilion",
                    Location = "45 Park Lane, Cape Town",
                    Capacity = 200,
                    ImageUrl = "https://placehold.co/600x400?text=Sunset+Pavilion"
                },
                new Venue
                {
                    VenueId = 3,
                    VenueName = "Ocean View Centre",
                    Location = "7 Beachfront Road, Durban",
                    Capacity = 350,
                    ImageUrl = "https://placehold.co/600x400?text=Ocean+View+Centre"
                }
            );

            // Seed placeholder data for Events
            modelBuilder.Entity<Event>().HasData(
                new Event
                {
                    EventId = 1,
                    EventName = "Annual Tech Conference",
                    EventDate = new DateTime(2025, 6, 15),
                    Description = "A gathering of tech innovators from across the country.",
                    ImageUrl = "https://placehold.co/600x400?text=Tech+Conference",
                    VenueId = null
                },
                new Event
                {
                    EventId = 2,
                    EventName = "Wedding Expo",
                    EventDate = new DateTime(2025, 7, 20),
                    Description = "Showcasing top wedding vendors and venues.",
                    ImageUrl = "https://placehold.co/600x400?text=Wedding+Expo",
                    VenueId = null
                }
            );
        }
    }
}
