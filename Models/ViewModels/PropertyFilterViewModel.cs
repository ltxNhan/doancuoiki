using EasyRentProject.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EasyRentProject.Models.ViewModels;

public class PropertyFilterViewModel
{
    public string? Location { get; set; }
    public int? CategoryId { get; set; }
    public string? PriceRange { get; set; }
    public List<Property> Properties { get; set; } = new();
    public List<SelectListItem> Categories { get; set; } = new();
}
