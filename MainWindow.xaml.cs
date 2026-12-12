using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace uhqHubDemo;

public partial class MainWindow : Window
{
    private const int HotkeyId = 0x5548;
    private const int WmHotkey = 0x0312;
    private const uint VkRightShift = 0xA1;
    private const uint SwpNoActivate = 0x0010;
    private const uint SwpShowWindow = 0x0040;
    private static readonly IntPtr HwndTopmost = new(-1);

    private readonly DispatcherTimer _watchTimer;
    private HwndSource? _source;
    private bool _userHidden;
    private bool _hotkeyRegistered;
    private IntPtr _robloxWindow;

    public MainWindow()
    {
        InitializeComponent();

        _watchTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(400) };
        _watchTimer.Tick += (_, _) => RefreshAttachment();
        Loaded += (_, _) =>
        {
            _watchTimer.Start();
            RefreshAttachment();
        };
        Closed += (_, _) =>
        {
            _watchTimer.Stop();
            if (_hotkeyRegistered)
                NativeMethods.UnregisterHotKey(new WindowInteropHelper(this).Handle, HotkeyId);
            _source?.RemoveHook(WindowProc);
        };
        SourceInitialized += (_, _) => RegisterOverlayHotkey();
    }

    private void RegisterOverlayHotkey()
    {
        var handle = new WindowInteropHelper(this).Handle;
        _source = HwndSource.FromHwnd(handle);
        _source?.AddHook(WindowProc);
        _hotkeyRegistered = NativeMethods.RegisterHotKey(handle, HotkeyId, 0, VkRightShift);
        if (!_hotkeyRegistered)
            ConnectionDetail.Text = "Right Shift is already registered by another app; use the Hide button only while visible.";
    }

    private IntPtr WindowProc(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message == WmHotkey && wParam.ToInt32() == HotkeyId)
        {
            _userHidden = !_userHidden;
            if (_userHidden)
                Hide();
            else
                RefreshAttachment();
            handled = true;
        }
        return IntPtr.Zero;
    }

    private void RefreshAttachment()
    {
        if (_userHidden)
            return;

        if (!TryGetForegroundRoblox(out var gameWindow, out var clientOrigin, out var clientSize))
        {
            _robloxWindow = IntPtr.Zero;
            if (IsVisible)
                Hide();
            ConnectionDot.Fill = new SolidColorBrush(Color.FromRgb(255, 179, 71));
            ConnectionTitle.Text = "Waiting for Roblox";
            ConnectionDetail.Text = "Open Roblox Player and bring its game window to the front.";
            return;
        }

        _robloxWindow = gameWindow;
        ConnectionDot.Fill = new SolidColorBrush(Color.FromRgb(53, 220, 135));
        ConnectionTitle.Text = "Connected to Roblox";
        ConnectionDetail.Text = $"Game window detected · {clientSize.Width} × {clientSize.Height} client area";

        var dpiTransform = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice;
        var dipOrigin = dpiTransform?.Transform(new Point(clientOrigin.X, clientOrigin.Y))
                        ?? new Point(clientOrigin.X, clientOrigin.Y);
        var newLeft = dipOrigin.X + 18;
        var newTop = dipOrigin.Y + 18;

        if (!IsVisible)
            Show();

        if (double.IsNaN(Left) || double.IsNaN(Top) || Math.Abs(Left - newLeft) > 2 || Math.Abs(Top - newTop) > 2)
        {
            Left = newLeft;
            Top = newTop;
        }

        Topmost = TopmostToggle.IsChecked == true;
        if (Topmost)
        {
            NativeMethods.SetWindowPos(new WindowInteropHelper(this).Handle, HwndTopmost,
                0, 0, 0, 0, SwpNoActivate | SwpShowWindow | 0x0001 | 0x0002);
        }
    }

    private static bool TryGetForegroundRoblox(out IntPtr gameWindow, out NativeMethods.POINT clientOrigin, out NativeMethods.SIZE clientSize)
    {
        gameWindow = IntPtr.Zero;
        clientOrigin = default;
        clientSize = default;

        var foreground = NativeMethods.GetForegroundWindow();
        if (foreground == IntPtr.Zero)
            return false;

        NativeMethods.GetWindowThreadProcessId(foreground, out var foregroundPid);
        if (foregroundPid == 0)
            return false;

        try
        {
            using var process = Process.GetProcessById((int)foregroundPid);
            if (!string.Equals(process.ProcessName, "RobloxPlayerBeta", StringComparison.OrdinalIgnoreCase))
                return false;
        }
        catch
        {
            return false;
        }

        if (!NativeMethods.IsWindowVisible(foreground) || NativeMethods.IsIconic(foreground))
            return false;

        if (!NativeMethods.GetClientRect(foreground, out var rect))
            return false;

        clientOrigin = new NativeMethods.POINT { X = rect.Left, Y = rect.Top };
        if (!NativeMethods.ClientToScreen(foreground, ref clientOrigin))
            return false;

        clientSize = new NativeMethods.SIZE
        {
            Width = Math.Max(0, rect.Right - rect.Left),
            Height = Math.Max(0, rect.Bottom - rect.Top)
        };
        if (clientSize.Width < 200 || clientSize.Height < 150)
            return false;

        gameWindow = foreground;
        return true;
    }

    private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed)
            DragMove();
    }

    private void Topmost_Changed(object sender, RoutedEventArgs e)
    {
        if (TopmostToggle is not null)
            Topmost = TopmostToggle.IsChecked == true;
    }

    private void Hide_Click(object sender, RoutedEventArgs e)
    {
        _userHidden = true;
        Hide();
    }

    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    private static class NativeMethods
    {
        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT { public int Left, Top, Right, Bottom; }

        [StructLayout(LayoutKind.Sequential)]
        internal struct POINT { public int X, Y; }

        [StructLayout(LayoutKind.Sequential)]
        internal struct SIZE { public int Width, Height; }

        [DllImport("user32.dll")]
        internal static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int width, int height, uint flags);
    }
}
