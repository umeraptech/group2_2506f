using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Controllers
{
    /// <summary>
    /// Serves the Information Hub (with 5 category links, newly added properties, and packages/discounts)
    /// as well as dedicated pages for Tourist Spots, Travel Information, Hotels, Restaurants, and Resorts.
    /// </summary>
    public class InformationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InformationController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Information overview page featuring the 5 directory links, newly launched hotels/restaurants/resorts,
        /// and active travel packages & discounts.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var model = new InformationOverviewViewModel
            {
                NewHotels = await _context.Hotels.AsNoTracking().Where(h => h.IsNew).ToListAsync(),
                NewRestaurants = await _context.Restaurants.AsNoTracking().Where(r => r.IsNew).ToListAsync(),
                NewResorts = await _context.Resorts.AsNoTracking().Where(r => r.IsNew).ToListAsync(),
                Packages = await _context.TravelPackages.AsNoTracking()
                    .OrderByDescending(p => p.DiscountPercent)
                    .ToListAsync(),
                TouristSpotsCount = await _context.TouristSpots.CountAsync(),
                TravelOptionsCount = await _context.TravelOptions.CountAsync(),
                HotelsCount = await _context.Hotels.CountAsync(),
                RestaurantsCount = await _context.Restaurants.CountAsync(),
                ResortsCount = await _context.Resorts.CountAsync()
            };

            return View(model);
        }

        /// <summary>
        /// Displays all Tourist Spots with optional category filtering (Beaches, Monuments, Mountains, etc.).
        /// </summary>
        public async Task<IActionResult> TouristSpots(string? category)
        {
            var query = _context.TouristSpots.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(s => s.Category == category);
            }

            ViewBag.SelectedCategory = category ?? "All";
            ViewBag.Categories = await _context.TouristSpots
                .Select(s => s.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            var spots = await query.OrderByDescending(s => s.IsFeatured).ThenBy(s => s.Name).ToListAsync();
            return View(spots);
        }

        /// <summary>
        /// Displays all available Transportation facilities (Flights, High-Speed Rail, Coaches, Cruises).
        /// </summary>
        public async Task<IActionResult> Travel(string? transportType)
        {
            var query = _context.TravelOptions.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(transportType))
            {
                query = query.Where(t => t.TransportType == transportType);
            }

            ViewBag.SelectedType = transportType ?? "All";
            ViewBag.TransportTypes = await _context.TravelOptions
                .Select(t => t.TransportType)
                .Distinct()
                .OrderBy(t => t)
                .ToListAsync();

            var options = await query.OrderByDescending(t => t.IsNew).ThenBy(t => t.Title).ToListAsync();
            return View(options);
        }

        /// <summary>
        /// Displays all partner Hotels including new arrivals and room discount offers.
        /// </summary>
        public async Task<IActionResult> Hotels()
        {
            var hotels = await _context.Hotels
                .AsNoTracking()
                .OrderByDescending(h => h.IsNew)
                .ThenByDescending(h => h.QualityStars)
                .ToListAsync();
            return View(hotels);
        }

        /// <summary>
        /// Displays all partner Restaurants including cuisine specialties and promotional offers.
        /// </summary>
        public async Task<IActionResult> Restaurants()
        {
            var restaurants = await _context.Restaurants
                .AsNoTracking()
                .OrderByDescending(r => r.IsNew)
                .ThenByDescending(r => r.QualityStars)
                .ToListAsync();
            return View(restaurants);
        }

        /// <summary>
        /// Displays all partner Resorts including beachfront, mountain spa, and overwater retreats.
        /// </summary>
        public async Task<IActionResult> Resorts()
        {
            var resorts = await _context.Resorts
                .AsNoTracking()
                .OrderByDescending(r => r.IsNew)
                .ThenByDescending(r => r.QualityStars)
                .ToListAsync();
            return View(resorts);
        }
    }
}
