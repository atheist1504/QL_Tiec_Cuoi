using System.Windows;
using System.Windows.Media;

namespace QLTiecCuoi.Desktop;

/// <summary>Màu dùng trong code, lấy từ Theme.xaml để XAML và code luôn cùng một bảng màu.</summary>
public static class Palette
{
    private static SolidColorBrush Get(string key) => (SolidColorBrush)Application.Current.Resources[key];

    public static SolidColorBrush Bg => Get("BgBrush");
    public static SolidColorBrush Surface => Get("SurfaceBrush");
    public static SolidColorBrush Text => Get("TextBrush");
    public static SolidColorBrush Gold => Get("GoldBrush");
    public static SolidColorBrush GoldSoft => Get("GoldSoftBrush");

    /// <summary>Còn trống / ổn.</summary>
    public static SolidColorBrush Free => Get("FreeBrush");

    /// <summary>Đang giữ chỗ / cần chú ý.</summary>
    public static SolidColorBrush Held => Get("HeldBrush");

    /// <summary>Đã đặt cọc / cảnh báo.</summary>
    public static SolidColorBrush Deposited => Get("DepositedBrush");

    /// <summary>Thông tin trung tính.</summary>
    public static SolidColorBrush Neutral => Get("NeutralBrush");

    public static SolidColorBrush Error => Get("ErrorBrush");
}
