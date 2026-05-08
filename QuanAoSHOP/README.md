# QuanAoSHOP

Ứng dụng quản lý bán quần áo - demo WPF (.NET Framework 4.7.2)

Yêu cầu:
- Visual Studio 2022/2026
- .NET Framework 4.7.2

Hướng dẫn chạy:
1. Mở solution `QuanAoSHOP.csproj` bằng Visual Studio.
2. Restore NuGet packages: `Tools -> NuGet Package Manager -> Package Manager Console` rồi chạy `Update-Package -Reinstall` hoặc `Restore NuGet Packages`.
3. Build solution.
4. Chạy ứng dụng (F5). Màn hình chính có thể mở Login và Products.

Tài khoản mặc định:
- Username: `admin`
- Password: `admin123`

Chuẩn bị DB:
- Ứng dụng sử dụng SQLite (System.Data.SQLite). DB file sẽ được tạo trong `|DataDirectory|` đường dẫn application (bin\Debug) là `QuanAoShop.db`.

Các module đã triển khai:
- Quản lý tài khoản: đăng ký, đăng nhập, đổi mật khẩu.
- Quản lý sản phẩm: CRUD cơ bản, danh sách sản phẩm.
- Giỏ hàng: thêm/xóa/checkout.
- Quản trị: quản lý sản phẩm, xem đơn hàng, cập nhật trạng thái, báo cáo doanh thu/tồn kho.

Nếu thiếu package MaterialDesign hoặc EF/SQLite, chạy cài thủ công trong Package Manager Console:
```
Install-Package EntityFramework -Version 6.4.4
Install-Package System.Data.SQLite.Core -Version 1.0.115.5
Install-Package System.Data.SQLite.EF6 -Version 1.0.115.5
Install-Package MaterialDesignThemes -Version 5.3.3-ci1349
Install-Package MaterialDesignColors -Version 5.3.3-ci1349
Install-Package Microsoft.Xaml.Behaviors.Wpf -Version 1.1.77
```

---

Next steps I can do for you:
- Create unit tests
- Create EF Migrations
- Create publish script
- Improve security

Contact: GitHub Copilot
