using KarnelTravelGuide.Models.ViewModels;
using KarnelTravelGuide.Services;
using Microsoft.AspNetCore.Mvc;

namespace KarnelTravelGuide.Controllers
{
    /// <summary>
    /// Handles both the standard Search Page (with link to Advanced Search) and the Advanced Search Page.
    /// Supports filtering Tourist Spots, Hotels, Restaurants, Resorts, and Travel Options by
    /// location, price, quality, quantity, and availability.
    /// </summary>
    public class SearchController : Controller
    {
        private readonly TravelSearchService _searchService;

        public SearchController(TravelSearchService searchService)
        {
            _searchService = searchService;
        }

        /// <summary>
        /// Standard search view allowing quick filtering across Tourist Spots and hospitality listings,
        /// with a prominent link to the Advanced Search page.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] SearchViewModel criteria)
        {
            // Mark HasSearched true whenever any filter parameter is supplied in the query string.
            criteria.HasSearched = Request.Query.Count > 0;
            var result = await _searchService.ExecuteSearchAsync(criteria);
            return View(result);
        }

        /// <summary>
        /// Multi-criteria Advanced Search page exposing full range filters (min/max price,
        /// quality rating, room/seat/villa quantity, availability toggle, spot category, and sorting).
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Advanced([FromQuery] SearchViewModel criteria)
        {
            criteria.HasSearched = true;
            var result = await _searchService.ExecuteSearchAsync(criteria);
            return View(result);
        }
    }
}
