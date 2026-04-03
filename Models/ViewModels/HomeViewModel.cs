using EasyRentProject.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace EasyRentProject.Models.ViewModels;

public class HomeViewModel
{
    public List<Property> FeaturedProperties { get; set; } = new();

    // Các mục để hiển thị trên form tìm kiếm ở trang chủ
    public List<SelectListItem> Categories { get; set; } = new();
    public List<SelectListItem> Locations { get; set; } = new();

    // Nếu muốn prefill khi mở trang (không bắt buộc)
    public int? SelectedCategoryId { get; set; }
    public string? SelectedLocation { get; set; }
    public string? SelectedPriceRange { get; set; }
}
