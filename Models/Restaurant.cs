using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a curated restaurant partner listing with cuisine, price tier, seating capacity, and deals.
    /// </summary>
    public class Restaurant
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
        public string Cuisine { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(1, 10000)]
        public decimal AveragePrice { get; set; }

        [Range(1, 5)]
        public int QualityStars { get; set; } = 4;

        [StringLength(60)]
        public string QualityLabel { get; set; } = "Fine Dining";

        [Range(0, 1000)]
        public int SeatingQuantity { get; set; } = 40;

        public bool IsAvailable { get; set; } = true;

        public bool IsNew { get; set; } = false;

        [Range(0, 90)]
        public int DiscountPercent { get; set; } = 0;

        [StringLength(250)]
        public string SignatureDishes { get; set; } = string.Empty;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/restaurant-default.svg";
    }
}
