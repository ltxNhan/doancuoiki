using EasyRentProject.Data;
using EasyRentProject.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace EasyRentProject.Controllers;

[Authorize(Roles = "Admin,Landlord")]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        var properties = await _context.Properties
            .Include(x => x.Category)
            .Where(x => x.OwnerId == user.Id || User.IsInRole("Admin"))
            .OrderByDescending(x => x.Id)
            .ToListAsync();

        return View(properties);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name");
        return View(new Property { IsAvailable = true, HasWifi = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Property property)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user is null) return Challenge();

        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", property.CategoryId);
            return View(property);
        }

        property.OwnerId = user.Id;
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đăng tin thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null) return NotFound();

        ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", property.CategoryId);
        return View(property);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Property property)
    {
        if (id != property.Id) return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.CategoryId = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", property.CategoryId);
            return View(property);
        }

        _context.Update(property);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Cập nhật tin thành công.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var property = await _context.Properties.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        if (property is null) return NotFound();
        return View(property);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property is null) return NotFound();

        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Đã xóa tin đăng.";
        return RedirectToAction(nameof(Index));
    }
}
