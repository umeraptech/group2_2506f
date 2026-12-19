using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a luxury or eco-retreat resort listing with villa/suite counts, star quality, and packages.
    /// </summary>
    public class Resort
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Country { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string ResortType { get; set; } = "Beachfront";

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 50000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 5)]
        public int QualityStars { get; set; } = 5;

        [StringLength(60)]
        public string QualityLabel { get; set; } = "5-Star All-Inclusive";

        [Range(0, 500)]
        public int VillaQuantity { get; set; } = 12;

        public bool IsAvailable { get; set; } = true;

        public bool IsNew { get; set; } = false;

        [Range(0, 90)]
        public int DiscountPercent { get; set; } = 0;

        [StringLength(250)]
        public string Facilities { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/resort-default.svg";
    }
}
