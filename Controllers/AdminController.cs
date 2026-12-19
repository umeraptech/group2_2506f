using System.Security.Claims;
using KarnelTravelGuide.Data;
using KarnelTravelGuide.Models;
using KarnelTravelGuide.Models.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KarnelTravelGuide.Controllers
{
    /// <summary>
    /// Provides authenticated administration capabilities to manage customer orders,
    /// review visitor feedback, and maintain travel catalog listings.
    /// </summary>
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction(nameof(Dashboard));
            }
            return View(new AdminLoginViewModel { ReturnUrl = returnUrl });
        }

        /// <summary>
        /// Authenticates administrator credentials against the PBKDF2-hashed AdminUsers table.
        /// </summary>
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(AdminLoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var admin = await _context.AdminUsers
                .FirstOrDefaultAsync(u => u.Username == model.Username.Trim());

            if (admin == null || !SecurityHelper.VerifyPassword(model.Password, admin.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, admin.Username),
                new(ClaimTypes.GivenName, admin.FullName),
                new(ClaimTypes.Role, admin.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Displays orders, feedbacks, and catalog management tabs.
        /// </summary>
        public async Task<IActionResult> Dashboard()
        {
            var vm = new AdminDashboardViewModel
            {
                Orders = await _context.BookingOrders.OrderByDescending(o => o.CreatedAt).ToListAsync(),
                Feedbacks = await _context.CustomerFeedbacks.OrderByDescending(f => f.SubmittedAt).ToListAsync(),
                TouristSpots = await _context.TouristSpots.OrderBy(s => s.Name).ToListAsync(),
                TravelOptions = await _context.TravelOptions.OrderBy(t => t.Title).ToListAsync(),
                Hotels = await _context.Hotels.OrderBy(h => h.Name).ToListAsync(),
                Restaurants = await _context.Restaurants.OrderBy(r => r.Name).ToListAsync(),
                Resorts = await _context.Resorts.OrderBy(r => r.Name).ToListAsync(),
                TravelPackages = await _context.TravelPackages.OrderBy(p => p.Title).ToListAsync()
            };
            return View(vm);
        }

        /// <summary>
        /// Updates the processing status of a customer booking order (Pending, Confirmed, Completed, Cancelled).
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOrderStatus(int id, string status)
        {
            var order = await _context.BookingOrders.FindAsync(id);
            if (order != null && !string.IsNullOrWhiteSpace(status))
            {
                order.Status = status;
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Order {order.OrderReference} updated to {status}.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        /// <summary>
        /// Adds a new Tourist Spot to the catalog from the Admin Dashboard.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTouristSpot(TouristSpot spot)
        {
            if (ModelState.IsValid)
            {
                spot.ImageUrl = "https://loremflickr.com/800/500/pakistan,mountains?lock=101";
                _context.TouristSpots.Add(spot);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Added tourist spot '{spot.Name}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTouristSpot(int id)
        {
            var spot = await _context.TouristSpots.FindAsync(id);
            if (spot != null)
            {
                _context.TouristSpots.Remove(spot);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Deleted tourist spot '{spot.Name}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        /// <summary>
        /// Adds a new Hotel listing to the catalog from the Admin Dashboard.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddHotel(Hotel hotel)
        {
            if (ModelState.IsValid)
            {
                hotel.ImageUrl = "https://loremflickr.com/800/500/pakistan,hotel?lock=102";
                hotel.IsNew = true;
                _context.Hotels.Add(hotel);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Added hotel '{hotel.Name}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHotel(int id)
        {
            var hotel = await _context.Hotels.FindAsync(id);
            if (hotel != null)
            {
                _context.Hotels.Remove(hotel);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Deleted hotel '{hotel.Name}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        /// <summary>
        /// Adds a new Travel Transportation route to the catalog from the Admin Dashboard.
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddTravelOption(TravelOption option)
        {
            if (ModelState.IsValid)
            {
                option.ImageUrl = "https://loremflickr.com/800/500/pakistan,travel?lock=103";
                option.IsNew = true;
                _context.TravelOptions.Add(option);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Added travel route '{option.Title}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTravelOption(int id)
        {
            var option = await _context.TravelOptions.FindAsync(id);
            if (option != null)
            {
                _context.TravelOptions.Remove(option);
                await _context.SaveChangesAsync();
                TempData["AdminMessage"] = $"Deleted travel route '{option.Title}'.";
            }
            return RedirectToAction(nameof(Dashboard));
        }
    }
}
