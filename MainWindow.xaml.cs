using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using UnrealManager.Services;

namespace UnrealManager;

public partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    // Dark title bar, so the frame matches the Aero Dark glass. Ignored before Windows 10 20H1.
    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        int on = 1;
        DwmSetWindowAttribute(new WindowInteropHelper(this).Handle, 20 /* DWMWA_USE_IMMERSIVE_DARK_MODE */, ref on, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

    private void OnReportBug(object sender, RoutedEventArgs e) => BugReportService.Open();
}
