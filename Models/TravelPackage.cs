using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a bundled travel package combining transport, accommodation, and guided tours with discounts.
    /// </summary>
    public class TravelPackage
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(140)]
        public string Title { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Destination { get; set; } = string.Empty;

        [Range(1, 60)]
        public int DurationDays { get; set; } = 5;

        [Required, StringLength(250)]
        public string IncludesSummary { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 100000)]
        public decimal OriginalPrice { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 100000)]
        public decimal DiscountedPrice { get; set; }

        [Range(0, 90)]
        public int DiscountPercent { get; set; }

        [Range(0, 500)]
        public int AvailableSlots { get; set; } = 15;

        public bool IsAvailable { get; set; } = true;

        public bool IsNew { get; set; } = true;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/package-default.svg";
    }
}
