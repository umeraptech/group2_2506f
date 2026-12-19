using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents an online tour, transportation, or accommodation booking order placed via Contact Us.
    /// </summary>
    public class BookingOrder
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string OrderReference { get; set; } = string.Empty;

        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string CustomerName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(120)]
        [Display(Name = "Email Address")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Required, Phone, StringLength(30)]
        [Display(Name = "Phone Number")]
        public string CustomerPhone { get; set; } = string.Empty;

        [Required, StringLength(60)]
        [Display(Name = "Service Category")]
        public string OrderCategory { get; set; } = "Tour Package";

        [Required, StringLength(160)]
        [Display(Name = "Selected Tour / Service")]
        public string ItemName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Preferred Travel Date")]
        public DateTime TravelDate { get; set; } = DateTime.Today.AddDays(14);

        [Range(1, 50)]
        [Display(Name = "Travelers / Rooms / Seats")]
        public int Quantity { get; set; } = 2;

        [Column(TypeName = "decimal(10,2)")]
        public decimal EstimatedTotal { get; set; }

        [StringLength(800)]
        [Display(Name = "Special Requests / Itinerary Notes")]
        public string? SpecialRequests { get; set; }

        [Required, StringLength(30)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Represents visitor feedback submitted on the Contact Us page.
    /// </summary>
    public class CustomerFeedback
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Your Name")]
        public string VisitorName { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(120)]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Range(1, 5)]
        [Display(Name = "Rating (1-5)")]
        public int Rating { get; set; } = 5;

        [Required, StringLength(60)]
        [Display(Name = "Feedback Topic")]
        public string Category { get; set; } = "Website Experience";

        [Required, StringLength(1000)]
        [Display(Name = "Your Feedback")]
        public string Comments { get; set; } = string.Empty;

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Represents an administrator account for managing Karnel Travel Guide inventory, orders, and feedback.
    /// </summary>
    public class AdminUser
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string Username { get; set; } = string.Empty;

        [Required, StringLength(128)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required, StringLength(40)]
        public string Role { get; set; } = "Administrator";
    }
}
