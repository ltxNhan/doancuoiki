using System.ComponentModel.DataAnnotations;

namespace EasyRentProject.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Loại nhà")]
    public string Name { get; set; } = string.Empty;
}
