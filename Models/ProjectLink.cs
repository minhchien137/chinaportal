namespace SakuraPortal.Models;

/// <summary>
/// Đại diện cho một trang web / module trong hệ sinh thái dự án Sakura.
/// </summary>
public class ProjectLink
{
    /// <summary>Tên hiển thị của trang web.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Đường dẫn đến trang web.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Icon hiển thị (emoji hoặc class icon, ví dụ Bootstrap Icons: "bi-globe").</summary>
    public string Icon { get; set; } = "🌸";

    /// <summary>Mô tả ngắn (tuỳ chọn).</summary>
    public string? Description { get; set; }
}
