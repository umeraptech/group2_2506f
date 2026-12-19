using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a partner hotel listing with pricing, star quality, room quantity, and promotional discounts.
    /// </summary>
    public class Hotel
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Country { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 50000)]
        public decimal PricePerNight { get; set; }

        [Range(1, 5)]
        public int QualityStars { get; set; } = 4;

        [StringLength(60)]
        public string QualityLabel { get; set; } = "4-Star Boutique";

        [Range(0, 1000)]
        public int RoomQuantity { get; set; } = 15;

        public bool IsAvailable { get; set; } = true;

        public bool IsNew { get; set; } = false;

        [Range(0, 90)]
        public int DiscountPercent { get; set; } = 0;

        [StringLength(250)]
        public string Amenities { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/hotel-default.svg";
    }
}
