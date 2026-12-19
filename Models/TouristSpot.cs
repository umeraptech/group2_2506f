using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a tourist destination or landmark featured in Karnel Travel Guide.
    /// Supports filtering by category (Beaches, Monuments, Mountains, etc.), location, price, and rating.
    /// </summary>
    public class TouristSpot
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Location { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Country { get; set; } = string.Empty;

        /// <summary>
        /// Classification such as Beaches, Monuments, Mountains, Islands, or Cultural Heritage.
        /// </summary>
        [Required, StringLength(60)]
        public string Category { get; set; } = string.Empty;

        [StringLength(80)]
        public string BestSeason { get; set; } = "Year-round";

        /// <summary>
        /// Standard guided entry or excursion fee in USD.
        /// </summary>
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100000)]
        public decimal EntryFee { get; set; }

        /// <summary>
        /// Quality / visitor rating from 1 to 5 stars.
        /// </summary>
        [Range(1, 5)]
        public int QualityStars { get; set; } = 5;

        /// <summary>
        /// Daily visitor group capacity available for guided tours.
        /// </summary>
        [Range(1, 5000)]
        public int GroupCapacity { get; set; } = 30;

        public bool IsAvailable { get; set; } = true;

        public bool IsFeatured { get; set; } = false;

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(300)]
        public string Highlights { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/spot-default.svg";
    }
}
