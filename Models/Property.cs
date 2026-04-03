using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EasyRentProject.Models;

public class Property
{
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    [Display(Name = "Tiêu đề")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Mô tả")]
    public string Description { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Địa chỉ")]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "Thành phố")]
    public string City { get; set; } = string.Empty;

    [Display(Name = "Quận/Huyện")]
    public string District { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Giá thuê")]
    [Range(0, 1000000000)]
    public decimal Price { get; set; }

    [Display(Name = "Diện tích")]
    [Range(0, 10000)]
    public double Area { get; set; }

    [Display(Name = "Số giường")]
    [Range(0, 20)]
    public int Beds { get; set; }

    [Display(Name = "Điều hòa")]
    public bool HasAirConditioner { get; set; }

    [Display(Name = "Wifi")]
    public bool HasWifi { get; set; }

    [Display(Name = "Bãi xe")]
    public bool HasParking { get; set; }

    [Display(Name = "Đã xác minh")]
    public bool IsVerified { get; set; }

    [Display(Name = "Hot")]
    public bool IsHot { get; set; }

    [Display(Name = "Cao cấp")]
    public bool IsPremium { get; set; }

    [Display(Name = "Còn trống")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Ảnh đại diện")]
    public string ImageUrl { get; set; } = string.Empty;

    [Display(Name = "Loại nhà")]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public string? OwnerId { get; set; }
    public ApplicationUser? Owner { get; set; }

    [NotMapped]
    public string PriceText => string.Format("{0:N0}", Price);
}
