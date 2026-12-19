using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KarnelTravelGuide.Models
{
    /// <summary>
    /// Represents a transportation service provided between cities and tourist destinations.
    /// </summary>
    public class TravelOption
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Mode of transport: Flight, High-Speed Rail, Luxury Coach, Cruise & Ferry, or Private Transfer.
        /// </summary>
        [Required, StringLength(60)]
        public string TransportType { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string OriginCity { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string DestinationCity { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string Duration { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100000)]
        public decimal Price { get; set; }

        [Range(1, 5)]
        public int QualityStars { get; set; } = 4;

        [Required, StringLength(50)]
        public string QualityTier { get; set; } = "Business";

        [Range(0, 2000)]
        public int SeatQuantity { get; set; } = 24;

        public bool IsAvailable { get; set; } = true;

        public bool IsNew { get; set; } = false;

        [StringLength(150)]
        public string ScheduleInfo { get; set; } = "Daily Departures";

        [Required, StringLength(1000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(260)]
        public string ImageUrl { get; set; } = "/images/travel-default.svg";
    }
}
