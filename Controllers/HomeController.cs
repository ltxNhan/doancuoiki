using EasyRentProject.Data;
using EasyRentProject.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using EasyRentProject.Models;
using System.Diagnostics;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var featured = await _context.Properties
            .Include(x => x.Category)
            .Where(x => x.IsAvailable)
            .OrderByDescending(x => x.IsPremium)
            .ThenByDescending(x => x.IsHot)
            .Take(6)
            .ToListAsync();

        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .Select(x => new SelectListItem { Value = x.Id.ToString(), Text = x.Name })
            .ToListAsync();

        // Lấy danh sách thành phố (hoặc district) để gợi ý vị trí trên trang chủ
        var locations = await _context.Properties
            .Where(p => p.IsAvailable && !string.IsNullOrEmpty(p.City))
            .Select(p => p.City!)
            .Distinct()
            .OrderBy(c => c)
            .Take(20)
            .ToListAsync();

        var locationItems = locations.Select(l => new SelectListItem { Value = l, Text = l }).ToList();

        var model = new HomeViewModel
        {
            FeaturedProperties = featured,
            Categories = categories,
            Locations = locationItems
        };

        return View(model);
    }

    public IActionResult About() => View();
    public IActionResult Contact() => View();
    public IActionResult Landlord() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
