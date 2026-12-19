using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models;
using KarnelTravelGuide.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace KarnelTravelGuide.Controllers
{
    /// <summary>
    /// Handles the Home page, About Us page, and global error handling.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders the landing page with featured tourist spots, active discount packages,
        /// newly added hotels/resorts/restaurants, live inventory counts, and visitor reviews.
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var viewModel = new HomeViewModel
            {
                FeaturedSpots = await _context.TouristSpots
                    .AsNoTracking()
                    .Where(s => s.IsFeatured)
                    .Take(4)
                    .ToListAsync(),

                FeaturedPackages = await _context.TravelPackages
                    .AsNoTracking()
                    .Where(p => p.IsAvailable)
                    .OrderByDescending(p => p.DiscountPercent)
                    .Take(4)
                    .ToListAsync(),

                NewHotels = await _context.Hotels
                    .AsNoTracking()
                    .Where(h => h.IsNew)
                    .Take(2)
                    .ToListAsync(),

                NewResorts = await _context.Resorts
                    .AsNoTracking()
                    .Where(r => r.IsNew)
                    .Take(2)
                    .ToListAsync(),

                NewRestaurants = await _context.Restaurants
                    .AsNoTracking()
                    .Where(r => r.IsNew)
                    .Take(2)
                    .ToListAsync(),

                RecentFeedbacks = await _context.CustomerFeedbacks
                    .AsNoTracking()
                    .OrderByDescending(f => f.SubmittedAt)
                    .Take(3)
                    .ToListAsync(),

                TotalSpotsCount = await _context.TouristSpots.CountAsync(),
                TotalHotelsCount = await _context.Hotels.CountAsync(),
                TotalResortsCount = await _context.Resorts.CountAsync(),
                TotalTravelRoutesCount = await _context.TravelOptions.CountAsync()
            };

            return View(viewModel);
        }

        /// <summary>
        /// Displays company background for Karnel Travels and details of transportation,
        /// tour packages, and combined transport + accommodation facilities.
        /// </summary>
        [Route("About")]
        [Route("Home/About")]
        public IActionResult About()
        {
            return View();
        }

        /// <summary>
        /// Displays friendly error details for unexpected server exceptions.
        /// </summary>
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
