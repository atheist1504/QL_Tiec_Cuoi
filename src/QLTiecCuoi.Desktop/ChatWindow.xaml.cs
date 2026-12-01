using System.Windows;
using System.Windows.Interop;

namespace QLTiecCuoi.Desktop;

/// <summary>Cửa sổ nổi chứa <see cref="ChatPanel"/>. Bấm phóng to (hoặc nhấp đúp thanh tiêu đề)
/// thì không phóng to mà gắn trợ lý vào cạnh phải màn hình chính.</summary>
public partial class ChatWindow : Window
{
    private const int WM_SYSCOMMAND = 0x0112;
    private const int SC_MAXIMIZE = 0xF030;

    /// <summary>Người dùng bấm phóng to: màn hình chính nên gắn khung chat vào.</summary>
    public event Action? DockRequested;

    public ChatWindow(ChatPanel panel)
    {
        InitializeComponent();
        panel.IsDocked = false;
        Content = panel;
        SourceInitialized += (_, _) => HwndSource.FromHwnd(new WindowInteropHelper(this).Handle).AddHook(Hook);
        Loaded += (_, _) => panel.FocusInput();
    }

    /// <summary>Gỡ khung chat ra để đem gắn chỗ khác mà không mất hội thoại.</summary>
    public ChatPanel DetachPanel()
    {
        var panel = (ChatPanel)Content;
        Content = null;
        return panel;
    }

    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_SYSCOMMAND && (wParam.ToInt64() & 0xFFF0) == SC_MAXIMIZE)
        {
            handled = true;
            Dispatcher.BeginInvoke(() => DockRequested?.Invoke());
        }
        return IntPtr.Zero;
    }
}
