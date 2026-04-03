using EasyRentProject.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace EasyRentProject.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider)
    {
        using var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = ["Admin", "Landlord", "Tenant"];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var adminEmail = "admin@easyrent.vn";
        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "EasyRent Admin"
            };
            await userManager.CreateAsync(admin, "Admin123!");
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        var landlordEmail = "landlord@easyrent.vn";
        var landlord = await userManager.FindByEmailAsync(landlordEmail);
        if (landlord is null)
        {
            landlord = new ApplicationUser
            {
                UserName = landlordEmail,
                Email = landlordEmail,
                EmailConfirmed = true,
                FullName = "Nguyễn Chủ Nhà"
            };
            await userManager.CreateAsync(landlord, "Landlord123!");
            await userManager.AddToRoleAsync(landlord, "Landlord");
        }

        if (!context.Categories.Any())
        {
            context.Categories.AddRange(
                new Category { Name = "Phòng trọ" },
                new Category { Name = "Chung cư mini" },
                new Category { Name = "Nhà nguyên căn" });
            await context.SaveChangesAsync();
        }

        if (!context.Properties.Any())
        {
            var categories = await context.Categories.ToListAsync();
            var phongTro = categories.First(x => x.Name == "Phòng trọ");
            var chungCuMini = categories.First(x => x.Name == "Chung cư mini");
            var nhaNguyenCan = categories.First(x => x.Name == "Nhà nguyên căn");

            context.Properties.AddRange(
                new Property
                {
                    Title = "Căn hộ studio ban công thoáng mát",
                    Description = "Phòng đầy đủ nội thất, gần sân bay, khu an ninh, phù hợp sinh viên và người đi làm.",
                    Address = "12A Cộng Hòa, Tân Bình, TP.HCM",
                    City = "TP.HCM",
                    District = "Tân Bình",
                    Price = 4500000,
                    Area = 30,
                    Beds = 1,
                    HasAirConditioner = true,
                    HasWifi = true,
                    HasParking = true,
                    IsVerified = true,
                    IsHot = false,
                    IsPremium = false,
                    IsAvailable = true,
                    CategoryId = chungCuMini.Id,
                    OwnerId = landlord.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=1200&q=80"
                },
                new Property
                {
                    Title = "Phòng trọ giá rẻ gần ĐHQG Hà Nội",
                    Description = "Giá tốt, gần trường, wifi miễn phí, bãi xe rộng, giờ giấc tự do.",
                    Address = "55 Xuân Thủy, Cầu Giấy, Hà Nội",
                    City = "Hà Nội",
                    District = "Cầu Giấy",
                    Price = 2800000,
                    Area = 20,
                    Beds = 1,
                    HasAirConditioner = false,
                    HasWifi = true,
                    HasParking = true,
                    IsVerified = false,
                    IsHot = true,
                    IsPremium = false,
                    IsAvailable = true,
                    CategoryId = phongTro.Id,
                    OwnerId = landlord.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1502672260266-1c1e52504495?w=1200&q=80"
                },
                new Property
                {
                    Title = "Căn 2PN view sông, trọn nội thất",
                    Description = "Căn hộ cao cấp, full nội thất, bảo vệ 24/7, gần trung tâm thương mại.",
                    Address = "Thảo Điền, Quận 2, TP.HCM",
                    City = "TP.HCM",
                    District = "Quận 2",
                    Price = 12000000,
                    Area = 65,
                    Beds = 2,
                    HasAirConditioner = true,
                    HasWifi = true,
                    HasParking = true,
                    IsVerified = false,
                    IsHot = false,
                    IsPremium = true,
                    IsAvailable = true,
                    CategoryId = nhaNguyenCan.Id,
                    OwnerId = landlord.Id,
                    ImageUrl = "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=1200&q=80"
                });

            await context.SaveChangesAsync();
        }
    }
}
