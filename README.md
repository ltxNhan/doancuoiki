# EasyRentProject

Project ASP.NET Core MVC hoàn chỉnh theo giao diện EasyRent, dùng Identity + EF Core + SQL Server.

## Công nghệ
- ASP.NET Core MVC (.NET 9)
- ASP.NET Core Identity
- Entity Framework Core
- SQL Server / LocalDB
- Razor Views

## Tài khoản mẫu sau khi chạy
- Admin: `admin@easyrent.vn` / `Admin123!`
- Landlord: `landlord@easyrent.vn` / `Landlord123!`

## Chức năng chính
- Trang chủ theo giao diện EasyRent
- Tìm kiếm phòng
- Xem chi tiết phòng
- Lưu phòng yêu thích
- Đăng ký / đăng nhập bằng Identity
- Phân quyền Tenant / Landlord / Admin
- Dashboard chủ nhà
- CRUD tin đăng trong Dashboard
- API `/api/properties`

## Cách chạy trong Visual Studio
1. Mở solution/project trong Visual Studio 2022.
2. Mở Package Manager Console.
3. Chạy:
   - `Add-Migration InitialCreate`
   - `Update-Database`
4. Run project.

## Lưu ý
- Trong môi trường này mình không có .NET SDK để build thử, nên project đã được dựng đầy đủ theo cấu trúc chuẩn nhưng bạn cần mở bằng Visual Studio để restore package, migration và chạy thực tế.
- Nếu muốn dùng SQL Server thật thay vì LocalDB, sửa `appsettings.json`.
