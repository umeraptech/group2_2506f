using System.ComponentModel.DataAnnotations;

namespace KarnelTravelGuide.Models.ViewModels
{
    /// <summary>
    /// Aggregates featured destinations, discounted packages, new arrivals, and statistics for the Home page.
    /// </summary>
    public class HomeViewModel
    {
        public List<TouristSpot> FeaturedSpots { get; set; } = new();
        public List<TravelPackage> FeaturedPackages { get; set; } = new();
        public List<Hotel> NewHotels { get; set; } = new();
        public List<Resort> NewResorts { get; set; } = new();
        public List<Restaurant> NewRestaurants { get; set; } = new();
        public List<CustomerFeedback> RecentFeedbacks { get; set; } = new();

        public int TotalSpotsCount { get; set; }
        public int TotalHotelsCount { get; set; }
        public int TotalResortsCount { get; set; }
        public int TotalTravelRoutesCount { get; set; }
    }

    /// <summary>
    /// Encapsulates criteria and filtered result sets for both the standard Search and Advanced Search pages.
    /// Supports filtering by keyword, category, location, price, quality, quantity, and availability.
    /// </summary>
    public class SearchViewModel
    {
        public string? Query { get; set; }

        /// <summary>
        /// Target domain filter: All, TouristSpots, Hotels, Restaurants, Resorts, or Travel.
        /// </summary>
        public string Category { get; set; } = "All";

        public string? Location { get; set; }

        /// <summary>
        /// Tourist spot sub-category filter (e.g., Beaches, Monuments, Mountains, Islands).
        /// </summary>
        public string? SpotCategory { get; set; }

        [Range(0, 100000)]
        public decimal? MinPrice { get; set; }

        [Range(0, 100000)]
        public decimal? MaxPrice { get; set; }

        [Range(1, 5)]
        public int? MinQuality { get; set; }

        [Range(1, 500)]
        public int? MinQuantity { get; set; }

        public bool OnlyAvailable { get; set; } = false;

        public string SortBy { get; set; } = "relevance";

        public bool HasSearched { get; set; } = false;

        public List<string> AvailableLocations { get; set; } = new();
        public List<string> AvailableSpotCategories { get; set; } = new();

        public List<TouristSpot> TouristSpots { get; set; } = new();
        public List<Hotel> Hotels { get; set; } = new();
        public List<Restaurant> Restaurants { get; set; } = new();
        public List<Resort> Resorts { get; set; } = new();
        public List<TravelOption> TravelOptions { get; set; } = new();

        public int TotalResults =>
            TouristSpots.Count + Hotels.Count + Restaurants.Count + Resorts.Count + TravelOptions.Count;
    }

    /// <summary>
    /// Provides data for the Information Hub page: 5 category links, newly added properties, and active packages/discounts.
    /// </summary>
    public class InformationOverviewViewModel
    {
        public List<Hotel> NewHotels { get; set; } = new();
        public List<Restaurant> NewRestaurants { get; set; } = new();
        public List<Resort> NewResorts { get; set; } = new();
        public List<TravelPackage> Packages { get; set; } = new();

        public int TouristSpotsCount { get; set; }
        public int TravelOptionsCount { get; set; }
        public int HotelsCount { get; set; }
        public int RestaurantsCount { get; set; }
        public int ResortsCount { get; set; }
    }

    /// <summary>
    /// Combines the Booking Order form and Customer Feedback form on the Contact Us page.
    /// </summary>
    public class ContactPageViewModel
    {
        public BookingOrder OrderForm { get; set; } = new();
        public CustomerFeedback FeedbackForm { get; set; } = new();

        public string? OrderSuccessReference { get; set; }
        public string? OrderSuccessItem { get; set; }
        public bool FeedbackSuccess { get; set; }

        public List<string> BookableItems { get; set; } = new();
        public List<CustomerFeedback> PublishedFeedbacks { get; set; } = new();
    }

    /// <summary>
    /// Login form model for the Administration Portal.
    /// </summary>
    public class AdminLoginViewModel
    {
        //[Required]
        public string Username { get; set; } = string.Empty;

        //[Required, DataType(DataType.Password)]

        public string Password { get; set; } = string.Empty;

        public string? ReturnUrl { get; set; }
    }

    /// <summary>
    /// Aggregates all manageable tables for the Admin Dashboard.
    /// </summary>
    public class AdminDashboardViewModel
    {
        public List<BookingOrder> Orders { get; set; } = new();
        public List<CustomerFeedback> Feedbacks { get; set; } = new();
        public List<TouristSpot> TouristSpots { get; set; } = new();
        public List<TravelOption> TravelOptions { get; set; } = new();
        public List<Hotel> Hotels { get; set; } = new();
        public List<Restaurant> Restaurants { get; set; } = new();
        public List<Resort> Resorts { get; set; } = new();
        public List<TravelPackage> TravelPackages { get; set; } = new();
    }
}
