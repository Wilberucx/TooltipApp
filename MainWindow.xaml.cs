using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;
using TooltipApp.Services;
using TooltipApp.Core;

namespace TooltipApp;

/// <summary>
/// Main tooltip window
/// </summary>
public partial class MainWindow : Window
{
    private readonly DispatcherTimer _hideTimer;
    private readonly ILogger _logger;
    private readonly PositionCalculator _positionCalculator;
    private readonly AnimationService _animationService;
    private readonly ThemeManager _themeManager;

    // Default Colors (fallback if theme not available)
    private const string DefaultBackground = "#1e1e1e";
    private const string DefaultBorder = "#333333";
    private const string DefaultText = "#ffffff";
    private const string DefaultAccentOptions = "#dbd6b9";
    private const string DefaultAccentNavigation = "#2d2d2d";
    private const string DefaultNavigationText = "#888888";

    public MainWindow()
    {
        InitializeComponent();

        // Get services from DI container
        _logger = App.GetService<ILogger>();
        _positionCalculator = App.GetService<PositionCalculator>();
        _animationService = App.GetService<AnimationService>();
        _themeManager = App.GetService<ThemeManager>();

        _hideTimer = new DispatcherTimer();
        InitializeWindow();
    }

    private void InitializeWindow()
    {
        this.Visibility = Visibility.Hidden;
        _hideTimer.Tick += (s, e) => HideTooltip();
        
        // Set properties that can only be set once (before window is shown)
        this.AllowsTransparency = true;
        this.WindowStyle = WindowStyle.None;
        this.Background = System.Windows.Media.Brushes.Transparent;
        this.ResizeMode = ResizeMode.NoResize;
        this.ShowActivated = false;
        this.Focusable = false;
    }

    public void UpdateUI(TooltipCommand command)
    {
        if (!command.Show)
        {
            HideTooltip();
            return;
        }

        // Apply window configuration
        ApplyWindowConfig(command.Window);

        // Apply styles
        ApplyStyles(command.Style);

        // Update title
        UpdateTitle(command.Title, command.Style);

        // Update content
        UpdateContent(command);

        // Update navigation
        UpdateNavigation(command.Navigation, command.Style);

        // Store target opacity
        double targetOpacity = command.Window?.Opacity ?? 0.98;

        // Prepare for animation: set opacity to 0 if we have an animation
        // This prevents the window from flashing fully visible before animation starts
        if (command.Animation?.Type != null && command.Animation.Type != AnimationType.None)
        {
            this.Opacity = 0;
        }
        else
        {
            this.Opacity = targetOpacity;
        }

        // Show window BEFORE measuring
        this.Visibility = Visibility.Visible;
        
        // Force measure and arrange to calculate size
        this.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
        this.Arrange(new Rect(this.DesiredSize));
        
        // Now UpdateLayout should work
        this.UpdateLayout();

        _logger.LogDebug("Before positioning: ActualWidth={Width}, ActualHeight={Height}, DesiredSize={Desired}", 
            this.ActualWidth, this.ActualHeight, this.DesiredSize);

        // Log screen diagnostics
        _logger.LogDebug("SystemParameters: VirtualScreen={L},{T} {W}x{H}, Primary={W}x{H}", 
            SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
            SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight,
            SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight);

        // Calculate DPI scale by comparing physical (WinForms) and logical (WPF) screen sizes
        // This is more robust than PresentationSource which might report 1.0 in some contexts
        double dpiScale = 1.0;
        try 
        {
            var primaryScreen = System.Windows.Forms.Screen.PrimaryScreen;
            if (primaryScreen != null && SystemParameters.PrimaryScreenWidth > 0)
            {
                dpiScale = primaryScreen.Bounds.Width / SystemParameters.PrimaryScreenWidth;
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to calculate DPI scale, defaulting to 1.0");
        }

        _logger.LogDebug("Calculated DPI Scale: {Scale} (Physical={P}, Logical={L})", 
            dpiScale, 
            System.Windows.Forms.Screen.PrimaryScreen?.Bounds.Width,
            SystemParameters.PrimaryScreenWidth);

        // Position window with DPI scale
        PositionWindow(command.Position, dpiScale);

        // Force window to be topmost
        // This ensures the window appears on top of other windows
        this.Topmost = true;

        // Animate show (this will set opacity correctly)
        _animationService.AnimateShow(this, command.Animation, targetOpacity);

        // Setup timeout
        SetupTimeout(command.TimeoutMs);

        _logger.LogDebug("Window updated: ID={Id}, Title={Title}", command.Id, command.Title);
    }

    private void ApplyWindowConfig(WindowConfig? config)
    {
        config ??= new WindowConfig();

        this.Topmost = config.Topmost;

        // Ensure window handle is created
        var hwnd = new System.Windows.Interop.WindowInteropHelper(this).EnsureHandle();

        // Apply extended window styles to prevent focus stealing
        const int GWL_EXSTYLE = -20;
        const int WS_EX_NOACTIVATE = 0x08000000;
        const int WS_EX_TRANSPARENT = 0x00000020;

        var extendedStyle = GetWindowLong(hwnd, GWL_EXSTYLE);

        // Always add WS_EX_NOACTIVATE to prevent stealing focus
        extendedStyle |= WS_EX_NOACTIVATE;

        // Add click-through if requested
        if (config.ClickThrough)
        {
            extendedStyle |= WS_EX_TRANSPARENT;
        }

        SetWindowLong(hwnd, GWL_EXSTYLE, extendedStyle);
    }

    private void ApplyStyles(StyleConfig? style)
    {
        style ??= new StyleConfig();

        MainBorder.Background = BrushFromHex(style.Background, DefaultBackground);
        MainBorder.BorderBrush = BrushFromHex(style.Border, DefaultBorder);
        MainBorder.BorderThickness = new Thickness(style.BorderThickness ?? 1);
        MainBorder.CornerRadius = new CornerRadius(style.CornerRadius ?? 8);

        if (style.Padding != null && style.Padding.Length == 4)
            MainBorder.Padding = new Thickness(style.Padding[0], style.Padding[1], style.Padding[2], style.Padding[3]);
        else
            MainBorder.Padding = new Thickness(16);

        if (style.MaxWidth.HasValue) this.MaxWidth = style.MaxWidth.Value;
        if (style.MaxHeight.HasValue) this.MaxHeight = style.MaxHeight.Value;
    }

    private void UpdateTitle(string? title, StyleConfig? style)
    {
        style ??= new StyleConfig();

        TitleText.Text = title?.ToUpper() ?? "";
        TitleText.Visibility = string.IsNullOrEmpty(title) ? Visibility.Collapsed : Visibility.Visible;
        TitleText.Foreground = BrushFromHex(style.Text, DefaultText);
        TitleText.FontSize = style.TitleFontSize ?? 14;

        // Apply font family if provided
        if (!string.IsNullOrEmpty(style.FontFamily))
        {
            try { TitleText.FontFamily = new System.Windows.Media.FontFamily(style.FontFamily); }
            catch { /* Fallback to default */ }
        }
    }

    private void UpdateContent(TooltipCommand command)
    {
        // Check if this is lazy_ui mode (legacy support)
        if (command.TooltipType == "lazy_ui")
        {
            StandardUiContainer.Visibility = Visibility.Collapsed;
            LazyUiContainer.Visibility = Visibility.Visible;
            UpdateLazyUi(command);
            return;
        }

        // Check if this is text_block mode (legacy support) or Content is a string
        if (command.TooltipType == "text_block" || (command.Content is string or JsonElement && command.Items == null))
        {
            StandardUiContainer.Visibility = Visibility.Visible;
            LazyUiContainer.Visibility = Visibility.Collapsed;
            ItemsContainer.Visibility = Visibility.Collapsed;
            ContentText.Visibility = Visibility.Visible;

            var content = command.Content?.ToString() ?? "";
            ContentText.Text = content;
            ContentText.Foreground = BrushFromHex(command.Style?.Text, DefaultText);
            ContentText.FontSize = command.Style?.ItemFontSize ?? 12;

            if (!string.IsNullOrEmpty(command.Style?.FontFamily))
            {
                try { ContentText.FontFamily = new System.Windows.Media.FontFamily(command.Style.FontFamily); }
                catch { }
            }
            else
            {
                ContentText.FontFamily = new System.Windows.Media.FontFamily("Consolas");
            }
            return;
        }

        // Standard items mode
        StandardUiContainer.Visibility = Visibility.Visible;
        LazyUiContainer.Visibility = Visibility.Collapsed;
        ItemsContainer.Visibility = Visibility.Visible;
        ContentText.Visibility = Visibility.Collapsed;

        UpdateItems(command.Items, command.Layout, command.Style);
    }

    private void UpdateItems(List<TooltipItem>? items, LayoutConfig? layout, StyleConfig? style)
    {
        ItemsContainer.Children.Clear();

        if (items == null || items.Count == 0)
            return;

        layout ??= new LayoutConfig();
        style ??= new StyleConfig();

        // For grid layout, use WrapPanel or UniformGrid
        if (layout.Mode == LayoutMode.Grid && layout.Columns > 1)
        {
            var grid = new UniformGrid
            {
                Columns = layout.Columns
            };

            foreach (var item in items)
            {
                var panel = CreateItemPanel(item, style);
                grid.Children.Add(panel);
            }

            ItemsContainer.Children.Add(grid);
        }
        else
        {
            // List layout
            foreach (var item in items)
            {
                var panel = CreateItemPanel(item, style);
                ItemsContainer.Children.Add(panel);
            }
        }
    }

    private StackPanel CreateItemPanel(TooltipItem item, StyleConfig style)
    {
        var panel = new StackPanel
        {
            Orientation = System.Windows.Controls.Orientation.Horizontal,
            Margin = new Thickness(0, 4, 24, 4)
        };

        // Use style.FontFamily if provided, otherwise fallback to Segoe UI
        var fontFamily = !string.IsNullOrEmpty(style.FontFamily)
            ? new System.Windows.Media.FontFamily(style.FontFamily)
            : new System.Windows.Media.FontFamily("Segoe UI");

        var keyBlock = new TextBlock
        {
            Text = item.Key,
            FontWeight = FontWeights.Bold,
            FontFamily = fontFamily,
            Width = 25,
            Foreground = BrushFromHex(item.Color ?? style.AccentOptions, DefaultAccentOptions),
            FontSize = style.ItemFontSize ?? 12
        };

        var descBlock = new TextBlock
        {
            Text = item.Description,
            FontFamily = fontFamily,
            Foreground = BrushFromHex(style.Text, DefaultText),
            FontSize = style.ItemFontSize ?? 12,
            Opacity = 0.9
        };

        panel.Children.Add(keyBlock);
        panel.Children.Add(descBlock);

        return panel;
    }

    private void UpdateNavigation(List<string>? navigation, StyleConfig? style)
    {
        style ??= new StyleConfig();

        NavContainer.Children.Clear();
        NavContainer.Visibility = Visibility.Collapsed;

        if (navigation == null || navigation.Count == 0)
            return;

        NavContainer.Visibility = Visibility.Visible;

        foreach (var navItem in navigation)
        {
            var border = new Border
            {
                Background = BrushFromHex(style.AccentNavigation, DefaultAccentNavigation),
                CornerRadius = new CornerRadius(4),
                Margin = new Thickness(4, 0, 4, 0),
                Padding = new Thickness(6, 2, 6, 2)
            };

            var textBlock = new TextBlock
            {
                Text = navItem,
                Foreground = BrushFromHex(style.NavigationText, DefaultNavigationText),
                FontSize = style.NavigationFontSize ?? 11
            };

            border.Child = textBlock;
            NavContainer.Children.Add(border);
        }
    }

    private void PositionWindow(PositionConfig? config, double dpiScale)
    {
        var (left, top) = _positionCalculator.CalculatePosition(
            config,
            this.ActualWidth,
            this.ActualHeight,
            dpiScale);

        this.Left = left;
        this.Top = top;
    }

    // Lazy UI support (existing code preserved for backward compatibility)
    private void UpdateLazyUi(TooltipCommand command)
    {
        LazyUiContent? content = null;

        try
        {
            if (command.Content is JsonElement element)
            {
                content = JsonSerializer.Deserialize<LazyUiContent>(element.GetRawText());
            }
            else if (command.Content is string jsonString)
            {
                content = JsonSerializer.Deserialize<LazyUiContent>(jsonString);
            }
        }
        catch { }

        if (content == null) return;

        // Apply Settings (Density, Font Size)
        ApplyLazySettings(content.Settings);

        // Header
        LazyTitle.Text = content.Title;
        LazyStatsText.Text = content.Stats?.ToString() ?? "";
        LazyStatusText.Text = content.Status.ToUpper();

        // Apply Theme
        var themeColors = ApplyLazyTheme(content.Theme);
        LazyStatusBadge.Background = GetColorFromTheme(themeColors, content.Status, "#9ece6a");

        // Sections
        foreach (var section in content.Sections)
        {
            foreach (var item in section.Items)
            {
                item.StatusColor = GetColorFromTheme(themeColors, item.Status, "#565f89");
            }
        }
        LazySectionsList.ItemsSource = content.Sections;

        // Logs
        foreach (var log in content.Logs)
        {
            log.LevelColor = GetColorFromTheme(themeColors, log.Level, "#ffffff");
        }
        LazyLogsList.ItemsSource = content.Logs;

        // Actions
        LazyActionsList.ItemsSource = content.Actions;
    }

    private Dictionary<string, System.Windows.Media.Brush> ApplyLazyTheme(Dictionary<string, string> theme)
    {
        var colors = new Dictionary<string, System.Windows.Media.Brush>();

        // Default mappings
        var defaults = new Dictionary<string, string>
        {
            { "clean", "#9ece6a" },
            { "loaded", "#9ece6a" },
            { "success", "#9ece6a" },
            { "working", "#e0af68" },
            { "pending", "#e0af68" },
            { "warning", "#e0af68" },
            { "error", "#f7768e" },
            { "disabled", "#565f89" },
            { "info", "#7aa2f7" }
        };

        // Merge defaults with user theme
        foreach (var kvp in defaults)
        {
            colors[kvp.Key] = BrushFromHex(theme.ContainsKey(kvp.Key) ? theme[kvp.Key] : kvp.Value, kvp.Value);
        }

        // Add any extra user keys
        foreach (var kvp in theme)
        {
            if (!colors.ContainsKey(kvp.Key))
            {
                colors[kvp.Key] = BrushFromHex(kvp.Value, "#ffffff");
            }
        }

        return colors;
    }

    private void ApplyLazySettings(LazySettings settings)
    {
        // Density
        double sectionBottomMargin = 16;
        double itemMargin = 2;
        double logMargin = 2;

        switch (settings.Density.ToLower())
        {
            case "compact":
                sectionBottomMargin = 8;
                itemMargin = 0;
                logMargin = 0;
                break;
            case "relaxed":
                sectionBottomMargin = 24;
                itemMargin = 6;
                logMargin = 4;
                break;
            case "normal":
            default:
                break;
        }

        this.Resources["SectionMargin"] = new Thickness(0, 0, 0, sectionBottomMargin);
        this.Resources["ItemMargin"] = new Thickness(0, itemMargin, 0, itemMargin);
        this.Resources["LogMargin"] = new Thickness(0, logMargin, 0, logMargin);

        // Font Size
        this.Resources["ItemFontSize"] = settings.FontSize;
        this.Resources["LogFontSize"] = Math.Max(10, settings.FontSize - 1);
    }

    private System.Windows.Media.Brush GetColorFromTheme(Dictionary<string, System.Windows.Media.Brush> themeColors, string key, string fallbackHex)
    {
        if (string.IsNullOrEmpty(key)) return BrushFromHex(fallbackHex, fallbackHex);

        var lowerKey = key.ToLower();
        if (themeColors.TryGetValue(lowerKey, out var brush))
        {
            return brush;
        }
        return BrushFromHex(fallbackHex, fallbackHex);
    }

    private System.Windows.Media.Brush BrushFromHex(string? hex, string fallback)
    {
        try
        {
            var colorCode = string.IsNullOrWhiteSpace(hex) ? fallback : hex;
            return (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(colorCode)!;
        }
        catch
        {
            return (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(fallback)!;
        }
    }

    private void HideTooltip()
    {
        _hideTimer.Stop();
        
        // Immediately hide the window without animation
        // This ensures the window is always hidden even if animations fail
        this.Visibility = Visibility.Hidden;
        this.Opacity = 0;
        
        _logger.LogDebug("Window hidden");
    }

    public new void Hide()
    {
        HideTooltip();
    }

    private void SetupTimeout(int timeoutMs)
    {
        _hideTimer.Stop();

        if (timeoutMs > 0)
        {
            _hideTimer.Interval = TimeSpan.FromMilliseconds(timeoutMs);
            _hideTimer.Start();
        }
    }

    // P/Invoke for window styles
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);
}
