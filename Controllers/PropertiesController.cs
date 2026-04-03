using EasyRentProject.Data;
using EasyRentProject.Models;
using EasyRentProject.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EasyRentProject.Controllers;

public class PropertiesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PropertiesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? location, int? categoryId, string? priceRange)
    {
        var query = _context.Properties.Include(x => x.Category).Where(x => x.IsAvailable).AsQueryable();

        if (!string.IsNullOrWhiteSpace(location))
        {
            query = query.Where(x => x.City.Contains(location) || x.District.Contains(location) || x.Address.Contains(location));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(x => x.CategoryId == categoryId);
        }

        if (!string.IsNullOrWhiteSpace(priceRange))
        {
            query = priceRange switch
            {
                "duoi-2" => query.Where(x => x.Price < 2000000),
                "2-5" => query.Where(x => x.Price >= 2000000 && x.Price <= 5000000),
                "tren-5" => query.Where(x => x.Price > 5000000),
                _ => query
            };
        }

        var model = new PropertyFilterViewModel
        {
            Location = location,
            CategoryId = categoryId,
            PriceRange = priceRange,
            Properties = await query.OrderByDescending(x => x.IsPremium).ThenByDescending(x => x.Id).ToListAsync(),
            Categories = await _context.Categories
                .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
                .ToListAsync()
        };

        return View(model);
    }

    public async Task<IActionResult> Details(int id)
    {
        var property = await _context.Properties
            .Include(x => x.Category)
            .Include(x => x.Owner)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (property is null) return NotFound();
        return View(property);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleFavorite(int id)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var favorite = await _context.Favorites.FirstOrDefaultAsync(x => x.UserId == user.Id && x.PropertyId == id);
        if (favorite is null)
        {
            _context.Favorites.Add(new Favorite { UserId = user.Id, PropertyId = id });
            TempData["Success"] = "Đã thêm phòng vào mục yêu thích.";
        }
        else
        {
            _context.Favorites.Remove(favorite);
            TempData["Success"] = "Đã bỏ phòng khỏi mục yêu thích.";
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
}
