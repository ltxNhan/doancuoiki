using EasyRentProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EasyRentProject.Controllers.Api;

[Route("api/[controller]")]
[ApiController]
public class PropertiesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PropertiesController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var data = await _context.Properties
            .Include(x => x.Category)
            .Where(x => x.IsAvailable)
            .OrderByDescending(x => x.IsPremium)
            .ThenByDescending(x => x.Id)
            .Take(12)
            .Select(p => new
            {
                p.Id,
                p.Title,
                p.Address,
                p.Area,
                p.Beds,
                p.HasAirConditioner,
                p.IsVerified,
                p.IsHot,
                p.IsPremium,
                p.ImageUrl,
                PriceText = string.Format("{0:N0}", p.Price)
            })
            .ToListAsync();

        return Ok(data);
    }
}
