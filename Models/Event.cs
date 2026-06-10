using System.ComponentModel.DataAnnotations;

namespace EventEase.Models
{
    public class Event
    {
        public int EventId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Event Name")]
        public string EventName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Event Date")]
        [DataType(DataType.Date)]
        public DateTime EventDate { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Event Type")]
        public int? EventTypeId { get; set; }

        // Navigation property
        public EventType? EventType { get; set; }

        // Foreign Key (optional - event can exist without a venue yet)
        [Display(Name = "Venue")]
        public int? VenueId { get; set; }

        // Navigation properties
        public Venue? Venue { get; set; }
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
