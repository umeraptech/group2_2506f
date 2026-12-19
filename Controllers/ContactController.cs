using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models;
using KarnelTravelGuide.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Controllers
{
    /// <summary>
    /// Manages the Contact Us page where customers can place tour/transport/accommodation orders
    /// and submit feedback about Karnel Travel Guide services.
    /// </summary>
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Renders the Contact Us page, optionally pre-filling the booking order form
        /// when navigated from a specific Package, Spot, Hotel, Resort, or Travel route.
        /// </summary>
        [HttpGet]
        [Route("Contact")]
        [Route("Contact/Index")]
        public async Task<IActionResult> Index(string? category, string? item)
        {
            var viewModel = await BuildContactViewModelAsync();

            if (!string.IsNullOrWhiteSpace(category))
            {
                viewModel.OrderForm.OrderCategory = category;
            }
            if (!string.IsNullOrWhiteSpace(item))
            {
                viewModel.OrderForm.ItemName = item;
            }

            return View(viewModel);
        }

        /// <summary>
        /// Validates and persists a customer's booking order to SQL Server,
        /// computing an estimated total from the selected catalog item's unit price.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder([Bind(Prefix = "OrderForm")] BookingOrder orderForm)
        {
            // OrderReference and Status are server-generated; remove any default model-state error if empty.
            ModelState.Remove("OrderForm.OrderReference");
            ModelState.Remove("OrderForm.Status");

            if (!ModelState.IsValid)
            {
                var invalidVm = await BuildContactViewModelAsync();
                invalidVm.OrderForm = orderForm;
                return View("Index", invalidVm);
            }

            // Compute unit price from catalog tables so EstimatedTotal reflects real pricing.
            decimal unitPrice = await ResolveUnitPriceAsync(orderForm.ItemName);
            orderForm.EstimatedTotal = unitPrice * orderForm.Quantity;
            orderForm.OrderReference = $"KTG-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";
            orderForm.Status = "Pending";
            orderForm.CreatedAt = DateTime.UtcNow;

            _context.BookingOrders.Add(orderForm);
            await _context.SaveChangesAsync();

            var successVm = await BuildContactViewModelAsync();
            successVm.OrderSuccessReference = orderForm.OrderReference;
            successVm.OrderSuccessItem = orderForm.ItemName;
            return View("Index", successVm);
        }

        /// <summary>
        /// Validates and saves visitor feedback submitted on the Contact Us page.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitFeedback([Bind(Prefix = "FeedbackForm")] CustomerFeedback feedbackForm)
        {
            if (!ModelState.IsValid)
            {
                var invalidVm = await BuildContactViewModelAsync();
                invalidVm.FeedbackForm = feedbackForm;
                return View("Index", invalidVm);
            }

            feedbackForm.SubmittedAt = DateTime.UtcNow;
            _context.CustomerFeedbacks.Add(feedbackForm);
            await _context.SaveChangesAsync();

            var successVm = await BuildContactViewModelAsync();
            successVm.FeedbackSuccess = true;
            return View("Index", successVm);
        }

        /// <summary>
        /// Looks up the catalog price of a selected package, hotel, resort, transport, restaurant, or tourist spot.
        /// </summary>
        private async Task<decimal> ResolveUnitPriceAsync(string itemName)
        {
            string normalized = itemName.Trim().ToLower();

            var pkg = await _context.TravelPackages.FirstOrDefaultAsync(p => p.Title.ToLower() == normalized);
            if (pkg != null) return pkg.DiscountedPrice;

            var travel = await _context.TravelOptions.FirstOrDefaultAsync(t => t.Title.ToLower() == normalized);
            if (travel != null) return travel.Price;

            var hotel = await _context.Hotels.FirstOrDefaultAsync(h => h.Name.ToLower() == normalized);
            if (hotel != null) return hotel.PricePerNight * (100 - hotel.DiscountPercent) / 100m;

            var resort = await _context.Resorts.FirstOrDefaultAsync(r => r.Name.ToLower() == normalized);
            if (resort != null) return resort.PricePerNight * (100 - resort.DiscountPercent) / 100m;

            var restaurant = await _context.Restaurants.FirstOrDefaultAsync(r => r.Name.ToLower() == normalized);
            if (restaurant != null) return restaurant.AveragePrice;

            var spot = await _context.TouristSpots.FirstOrDefaultAsync(s => s.Name.ToLower() == normalized);
            if (spot != null) return spot.EntryFee;

            return 150.00m; // Base consultation/custom itinerary deposit rate.
        }

        /// <summary>
        /// Builds dropdown catalog options and loads recent customer feedback for the Contact Us view.
        /// </summary>
        private async Task<ContactPageViewModel> BuildContactViewModelAsync()
        {
            var items = new List<string>();
            items.AddRange(await _context.TravelPackages.Select(p => p.Title).ToListAsync());
            items.AddRange(await _context.TravelOptions.Select(t => t.Title).ToListAsync());
            items.AddRange(await _context.Hotels.Select(h => h.Name).ToListAsync());
            items.AddRange(await _context.Resorts.Select(r => r.Name).ToListAsync());
            items.AddRange(await _context.Restaurants.Select(r => r.Name).ToListAsync());
            items.AddRange(await _context.TouristSpots.Select(s => s.Name).ToListAsync());

            return new ContactPageViewModel
            {
                BookableItems = items.Distinct().OrderBy(x => x).ToList(),
                PublishedFeedbacks = await _context.CustomerFeedbacks
                    .AsNoTracking()
                    .OrderByDescending(f => f.SubmittedAt)
                    .Take(5)
                    .ToListAsync()
            };
        }
    }
}
