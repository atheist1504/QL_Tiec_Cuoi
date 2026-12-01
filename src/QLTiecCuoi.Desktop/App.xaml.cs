using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace QLTiecCuoi.Desktop;

public partial class App : Application
{
    private static readonly BitmapFrame AppIcon =
        BitmapFrame.Create(new Uri("pack://application:,,,/Assets/app.ico", UriKind.Absolute));

    protected override void OnStartup(StartupEventArgs e)
    {
        // Mọi cửa sổ (lịch sảnh, báo giá, hợp đồng, chat...) dùng chung icon, nền tối và thanh tiêu đề tối.
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((sender, _) =>
            {
                if (sender is not Window w) return;
                w.Icon ??= AppIcon;
                w.Background = Palette.Bg;
                w.Foreground = Palette.Text;
                DarkTitleBar(w);
            }));
        base.OnStartup(e);
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    /// <summary>Thanh tiêu đề Windows màu tối cùng tông với app (Windows 11; Windows 10 chỉ đổi được sang tối).</summary>
    private static void DarkTitleBar(Window w)
    {
        var hwnd = new WindowInteropHelper(w).Handle;
        if (hwnd == IntPtr.Zero) return;
        var on = 1;
        DwmSetWindowAttribute(hwnd, 20, ref on, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
        var caption = ColorRef(Palette.Bg.Color);
        DwmSetWindowAttribute(hwnd, 35, ref caption, sizeof(int)); // DWMWA_CAPTION_COLOR
        var border = ColorRef(Color.FromRgb(0x3A, 0x3A, 0x41));
        DwmSetWindowAttribute(hwnd, 34, ref border, sizeof(int)); // DWMWA_BORDER_COLOR
        var text = ColorRef(Palette.Gold.Color);
        DwmSetWindowAttribute(hwnd, 36, ref text, sizeof(int)); // DWMWA_TEXT_COLOR
    }

    private static int ColorRef(Color c) => c.R | (c.G << 8) | (c.B << 16);
}
