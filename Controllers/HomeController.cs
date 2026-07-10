using Microsoft.AspNetCore.Mvc;
using SakuraPortal.Models;

namespace SakuraPortal.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // 👉 Sửa / thêm các trang web của dự án Sakura tại đây
        var projects = new List<ProjectLink>
        {
            new() { Name = "Sakura Web",     Url = "https://example.com",        Icon = "🌸", Description = "Trang chủ dự án Sakura" },
            new() { Name = "Sakura Admin",   Url = "https://admin.example.com",  Icon = "⚙️", Description = "Trang quản trị hệ thống" },
            new() { Name = "Sakura API",     Url = "https://api.example.com",    Icon = "🔌", Description = "API & tài liệu Swagger" },
            new() { Name = "Sakura Report",  Url = "https://report.example.com", Icon = "📊", Description = "Báo cáo & thống kê" },
            new() { Name = "Sakura Docs",    Url = "https://docs.example.com",   Icon = "📖", Description = "Tài liệu hướng dẫn" },
        };

        return View(projects);
    }

    public IActionResult Error()
    {
        return View();
    }
}
