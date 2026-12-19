using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models;
using KarnelTravelGuide.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Services
{
    /// <summary>
    /// Shared query engine powering both the standard Search page and the Advanced Search page.
    /// Applies consistent filtering across location, price, quality stars, quantity, and availability.
    /// </summary>
    public class TravelSearchService
    {
        private readonly ApplicationDbContext _context;

        public TravelSearchService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Executes a unified search across Tourist Spots, Hotels, Restaurants, Resorts, and Travel Options
        /// based on the user's filter criteria and populates dropdown metadata.
        /// </summary>
        public async Task<SearchViewModel> ExecuteSearchAsync(SearchViewModel criteria)
        {
            // Populate filter dropdown lists from distinct database values.
            criteria.AvailableLocations = await GetDistinctLocationsAsync();
            criteria.AvailableSpotCategories = await _context.TouristSpots
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            string keyword = criteria.Query?.Trim().ToLower() ?? string.Empty;
            string location = criteria.Location?.Trim().ToLower() ?? string.Empty;
            string category = string.IsNullOrWhiteSpace(criteria.Category) ? "All" : criteria.Category;

            bool includeAll = category.Equals("All", StringComparison.OrdinalIgnoreCase);

            // 1. Filter Tourist Spots (beaches, monuments, mountains, islands, heritage).
            if (includeAll || category.Equals("TouristSpots", StringComparison.OrdinalIgnoreCase))
            {
                var spotsQuery = _context.TouristSpots.AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    spotsQuery = spotsQuery.Where(s =>
                        s.Name.ToLower().Contains(keyword) ||
                        s.Category.ToLower().Contains(keyword) ||
                        s.Location.ToLower().Contains(keyword) ||
                        s.Country.ToLower().Contains(keyword) ||
                        s.Description.ToLower().Contains(keyword) ||
                        s.Highlights.ToLower().Contains(keyword));
                }

                if (!string.IsNullOrEmpty(location))
                {
                    spotsQuery = spotsQuery.Where(s =>
                        s.Location.ToLower().Contains(location) ||
                        s.Country.ToLower().Contains(location));
                }

                if (!string.IsNullOrWhiteSpace(criteria.SpotCategory))
                {
                    string spotCat = criteria.SpotCategory.Trim().ToLower();
                    spotsQuery = spotsQuery.Where(s => s.Category.ToLower() == spotCat);
                }

                if (criteria.MinPrice.HasValue)
                    spotsQuery = spotsQuery.Where(s => s.EntryFee >= criteria.MinPrice.Value);

                if (criteria.MaxPrice.HasValue)
                    spotsQuery = spotsQuery.Where(s => s.EntryFee <= criteria.MaxPrice.Value);

                if (criteria.MinQuality.HasValue)
                    spotsQuery = spotsQuery.Where(s => s.QualityStars >= criteria.MinQuality.Value);

                if (criteria.MinQuantity.HasValue)
                    spotsQuery = spotsQuery.Where(s => s.GroupCapacity >= criteria.MinQuantity.Value);

                if (criteria.OnlyAvailable)
                    spotsQuery = spotsQuery.Where(s => s.IsAvailable);

                criteria.TouristSpots = await ApplySpotSort(spotsQuery, criteria.SortBy).ToListAsync();
            }

            // 2. Filter Hotels by location, price per night, star quality, room quantity, and availability.
            if (includeAll || category.Equals("Hotels", StringComparison.OrdinalIgnoreCase))
            {
                var hotelsQuery = _context.Hotels.AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    hotelsQuery = hotelsQuery.Where(h =>
                        h.Name.ToLower().Contains(keyword) ||
                        h.Location.ToLower().Contains(keyword) ||
                        h.Country.ToLower().Contains(keyword) ||
                        h.Amenities.ToLower().Contains(keyword) ||
                        h.Description.ToLower().Contains(keyword));
                }

                if (!string.IsNullOrEmpty(location))
                {
                    hotelsQuery = hotelsQuery.Where(h =>
                        h.Location.ToLower().Contains(location) ||
                        h.Country.ToLower().Contains(location));
                }

                if (criteria.MinPrice.HasValue)
                    hotelsQuery = hotelsQuery.Where(h => h.PricePerNight >= criteria.MinPrice.Value);

                if (criteria.MaxPrice.HasValue)
                    hotelsQuery = hotelsQuery.Where(h => h.PricePerNight <= criteria.MaxPrice.Value);

                if (criteria.MinQuality.HasValue)
                    hotelsQuery = hotelsQuery.Where(h => h.QualityStars >= criteria.MinQuality.Value);

                if (criteria.MinQuantity.HasValue)
                    hotelsQuery = hotelsQuery.Where(h => h.RoomQuantity >= criteria.MinQuantity.Value);

                if (criteria.OnlyAvailable)
                    hotelsQuery = hotelsQuery.Where(h => h.IsAvailable && h.RoomQuantity > 0);

                criteria.Hotels = await ApplyHotelSort(hotelsQuery, criteria.SortBy).ToListAsync();
            }

            // 3. Filter Restaurants by location, cuisine/keyword, average price, quality, seating quantity, and availability.
            if (includeAll || category.Equals("Restaurants", StringComparison.OrdinalIgnoreCase))
            {
                var restQuery = _context.Restaurants.AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    restQuery = restQuery.Where(r =>
                        r.Name.ToLower().Contains(keyword) ||
                        r.Cuisine.ToLower().Contains(keyword) ||
                        r.Location.ToLower().Contains(keyword) ||
                        r.Country.ToLower().Contains(keyword) ||
                        r.SignatureDishes.ToLower().Contains(keyword) ||
                        r.Description.ToLower().Contains(keyword));
                }

                if (!string.IsNullOrEmpty(location))
                {
                    restQuery = restQuery.Where(r =>
                        r.Location.ToLower().Contains(location) ||
                        r.Country.ToLower().Contains(location));
                }

                if (criteria.MinPrice.HasValue)
                    restQuery = restQuery.Where(r => r.AveragePrice >= criteria.MinPrice.Value);

                if (criteria.MaxPrice.HasValue)
                    restQuery = restQuery.Where(r => r.AveragePrice <= criteria.MaxPrice.Value);

                if (criteria.MinQuality.HasValue)
                    restQuery = restQuery.Where(r => r.QualityStars >= criteria.MinQuality.Value);

                if (criteria.MinQuantity.HasValue)
                    restQuery = restQuery.Where(r => r.SeatingQuantity >= criteria.MinQuantity.Value);

                if (criteria.OnlyAvailable)
                    restQuery = restQuery.Where(r => r.IsAvailable && r.SeatingQuantity > 0);

                criteria.Restaurants = await ApplyRestaurantSort(restQuery, criteria.SortBy).ToListAsync();
            }

            // 4. Filter Resorts by location, price per night, star quality, villa quantity, and availability.
            if (includeAll || category.Equals("Resorts", StringComparison.OrdinalIgnoreCase))
            {
                var resortQuery = _context.Resorts.AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    resortQuery = resortQuery.Where(r =>
                        r.Name.ToLower().Contains(keyword) ||
                        r.ResortType.ToLower().Contains(keyword) ||
                        r.Location.ToLower().Contains(keyword) ||
                        r.Country.ToLower().Contains(keyword) ||
                        r.Facilities.ToLower().Contains(keyword) ||
                        r.Description.ToLower().Contains(keyword));
                }

                if (!string.IsNullOrEmpty(location))
                {
                    resortQuery = resortQuery.Where(r =>
                        r.Location.ToLower().Contains(location) ||
                        r.Country.ToLower().Contains(location));
                }

                if (criteria.MinPrice.HasValue)
                    resortQuery = resortQuery.Where(r => r.PricePerNight >= criteria.MinPrice.Value);

                if (criteria.MaxPrice.HasValue)
                    resortQuery = resortQuery.Where(r => r.PricePerNight <= criteria.MaxPrice.Value);

                if (criteria.MinQuality.HasValue)
                    resortQuery = resortQuery.Where(r => r.QualityStars >= criteria.MinQuality.Value);

                if (criteria.MinQuantity.HasValue)
                    resortQuery = resortQuery.Where(r => r.VillaQuantity >= criteria.MinQuantity.Value);

                if (criteria.OnlyAvailable)
                    resortQuery = resortQuery.Where(r => r.IsAvailable && r.VillaQuantity > 0);

                criteria.Resorts = await ApplyResortSort(resortQuery, criteria.SortBy).ToListAsync();
            }

            // 5. Filter Transportation Options by origin/destination, price, quality tier, seat quantity, and availability.
            if (includeAll || category.Equals("Travel", StringComparison.OrdinalIgnoreCase))
            {
                var travelQuery = _context.TravelOptions.AsNoTracking().AsQueryable();

                if (!string.IsNullOrEmpty(keyword))
                {
                    travelQuery = travelQuery.Where(t =>
                        t.Title.ToLower().Contains(keyword) ||
                        t.TransportType.ToLower().Contains(keyword) ||
                        t.OriginCity.ToLower().Contains(keyword) ||
                        t.DestinationCity.ToLower().Contains(keyword) ||
                        t.Description.ToLower().Contains(keyword));
                }

                if (!string.IsNullOrEmpty(location))
                {
                    travelQuery = travelQuery.Where(t =>
                        t.OriginCity.ToLower().Contains(location) ||
                        t.DestinationCity.ToLower().Contains(location));
                }

                if (criteria.MinPrice.HasValue)
                    travelQuery = travelQuery.Where(t => t.Price >= criteria.MinPrice.Value);

                if (criteria.MaxPrice.HasValue)
                    travelQuery = travelQuery.Where(t => t.Price <= criteria.MaxPrice.Value);

                if (criteria.MinQuality.HasValue)
                    travelQuery = travelQuery.Where(t => t.QualityStars >= criteria.MinQuality.Value);

                if (criteria.MinQuantity.HasValue)
                    travelQuery = travelQuery.Where(t => t.SeatQuantity >= criteria.MinQuantity.Value);

                if (criteria.OnlyAvailable)
                    travelQuery = travelQuery.Where(t => t.IsAvailable && t.SeatQuantity > 0);

                criteria.TravelOptions = await ApplyTravelSort(travelQuery, criteria.SortBy).ToListAsync();
            }

            return criteria;
        }

        private async Task<List<string>> GetDistinctLocationsAsync()
        {
            var spotLocs = await _context.TouristSpots.Select(s => s.Location).ToListAsync();
            var hotelLocs = await _context.Hotels.Select(h => h.Location).ToListAsync();
            var restLocs = await _context.Restaurants.Select(r => r.Location).ToListAsync();
            var resortLocs = await _context.Resorts.Select(r => r.Location).ToListAsync();

            return spotLocs
                .Concat(hotelLocs)
                .Concat(restLocs)
                .Concat(resortLocs)
                .Where(l => !string.IsNullOrWhiteSpace(l))
                .Distinct()
                .OrderBy(l => l)
                .ToList();
        }

        private static IQueryable<TouristSpot> ApplySpotSort(IQueryable<TouristSpot> q, string sortBy) => sortBy switch
        {
            "price_asc" => q.OrderBy(x => x.EntryFee),
            "price_desc" => q.OrderByDescending(x => x.EntryFee),
            "quality_desc" => q.OrderByDescending(x => x.QualityStars).ThenBy(x => x.EntryFee),
            _ => q.OrderByDescending(x => x.IsFeatured).ThenBy(x => x.Name)
        };

        private static IQueryable<Hotel> ApplyHotelSort(IQueryable<Hotel> q, string sortBy) => sortBy switch
        {
            "price_asc" => q.OrderBy(x => x.PricePerNight),
            "price_desc" => q.OrderByDescending(x => x.PricePerNight),
            "quality_desc" => q.OrderByDescending(x => x.QualityStars).ThenBy(x => x.PricePerNight),
            _ => q.OrderByDescending(x => x.IsNew).ThenBy(x => x.Name)
        };

        private static IQueryable<Restaurant> ApplyRestaurantSort(IQueryable<Restaurant> q, string sortBy) => sortBy switch
        {
            "price_asc" => q.OrderBy(x => x.AveragePrice),
            "price_desc" => q.OrderByDescending(x => x.AveragePrice),
            "quality_desc" => q.OrderByDescending(x => x.QualityStars).ThenBy(x => x.AveragePrice),
            _ => q.OrderByDescending(x => x.IsNew).ThenBy(x => x.Name)
        };

        private static IQueryable<Resort> ApplyResortSort(IQueryable<Resort> q, string sortBy) => sortBy switch
        {
            "price_asc" => q.OrderBy(x => x.PricePerNight),
            "price_desc" => q.OrderByDescending(x => x.PricePerNight),
            "quality_desc" => q.OrderByDescending(x => x.QualityStars).ThenBy(x => x.PricePerNight),
            _ => q.OrderByDescending(x => x.IsNew).ThenBy(x => x.Name)
        };

        private static IQueryable<TravelOption> ApplyTravelSort(IQueryable<TravelOption> q, string sortBy) => sortBy switch
        {
            "price_asc" => q.OrderBy(x => x.Price),
            "price_desc" => q.OrderByDescending(x => x.Price),
            "quality_desc" => q.OrderByDescending(x => x.QualityStars).ThenBy(x => x.Price),
            _ => q.OrderByDescending(x => x.IsNew).ThenBy(x => x.Title)
        };
    }
}
