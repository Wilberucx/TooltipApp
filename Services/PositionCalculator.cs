using System.Windows;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;

namespace TooltipApp.Services;

/// <summary>
/// Calculates window position based on anchor, offsets, and multi-monitor support
/// </summary>
public class PositionCalculator
{
    private readonly ILogger _logger;

    public PositionCalculator(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Calculate window position based on configuration
    /// </summary>
    public (double Left, double Top) CalculatePosition(
        PositionConfig? config,
        double windowWidth,
        double windowHeight,
        double dpiScale = 1.0)
    {
        config ??= new PositionConfig();

        // If absolute position is specified, use it
        if (config.X.HasValue && config.Y.HasValue)
        {
            _logger.LogDebug("Using absolute position: X={X}, Y={Y}", config.X, config.Y);
            return (config.X.Value, config.Y.Value);
        }

        // Get screen bounds (with multi-monitor support)
        var screen = GetTargetScreen(config.Monitor);
        var screenBounds = screen.WorkingArea;

        _logger.LogDebug("Physical Screen bounds: X={X}, Y={Y}, W={W}, H={H}, DPI Scale={Scale}",
            screenBounds.X, screenBounds.Y, screenBounds.Width, screenBounds.Height, dpiScale);

        // Convert physical screen bounds to logical pixels for WPF
        var logicalBounds = new System.Drawing.Rectangle(
            (int)(screenBounds.X / dpiScale),
            (int)(screenBounds.Y / dpiScale),
            (int)(screenBounds.Width / dpiScale),
            (int)(screenBounds.Height / dpiScale)
        );

        _logger.LogDebug("Logical Screen bounds: X={X}, Y={Y}, W={W}, H={H}",
            logicalBounds.X, logicalBounds.Y, logicalBounds.Width, logicalBounds.Height);

        // Calculate base position from anchor using logical bounds
        var (left, top) = CalculateAnchorPosition(
            config.Anchor,
            logicalBounds,
            windowWidth,
            windowHeight);

        // Apply offsets
        left += config.OffsetX;
        top += config.OffsetY;

        // Ensure window stays on screen
        left = Math.Max(logicalBounds.Left, Math.Min(left, logicalBounds.Right - windowWidth));
        top = Math.Max(logicalBounds.Top, Math.Min(top, logicalBounds.Bottom - windowHeight));

        _logger.LogDebug("Calculated position: Left={Left}, Top={Top}", left, top);
        return (left, top);
    }

    /// <summary>
    /// Get target screen for positioning
    /// </summary>
    private Screen GetTargetScreen(int? monitorIndex)
    {
        var screens = Screen.AllScreens;

        if (monitorIndex.HasValue && monitorIndex.Value >= 0 && monitorIndex.Value < screens.Length)
        {
            _logger.LogDebug("Using monitor {Index}", monitorIndex.Value);
            return screens[monitorIndex.Value];
        }

        _logger.LogDebug("Using primary screen");
        return Screen.PrimaryScreen ?? screens[0];
    }

    /// <summary>
    /// Calculate position based on anchor point
    /// </summary>
    private (double Left, double Top) CalculateAnchorPosition(
        Anchor anchor,
        System.Drawing.Rectangle screenBounds,
        double windowWidth,
        double windowHeight)
    {
        const int DefaultMargin = 20;

        return anchor switch
        {
            Anchor.TopLeft => (
                screenBounds.Left + DefaultMargin,
                screenBounds.Top + DefaultMargin
            ),
            Anchor.TopCenter => (
                screenBounds.Left + (screenBounds.Width - windowWidth) / 2,
                screenBounds.Top + DefaultMargin
            ),
            Anchor.TopRight => (
                screenBounds.Right - windowWidth - DefaultMargin,
                screenBounds.Top + DefaultMargin
            ),
            Anchor.CenterLeft => (
                screenBounds.Left + DefaultMargin,
                screenBounds.Top + (screenBounds.Height - windowHeight) / 2
            ),
            Anchor.Center => (
                screenBounds.Left + (screenBounds.Width - windowWidth) / 2,
                screenBounds.Top + (screenBounds.Height - windowHeight) / 2
            ),
            Anchor.CenterRight => (
                screenBounds.Right - windowWidth - DefaultMargin,
                screenBounds.Top + (screenBounds.Height - windowHeight) / 2
            ),
            Anchor.BottomLeft => (
                screenBounds.Left + DefaultMargin,
                screenBounds.Bottom - windowHeight - 50
            ),
            Anchor.BottomCenter => (
                screenBounds.Left + (screenBounds.Width - windowWidth) / 2,
                screenBounds.Bottom - windowHeight - 50
            ),
            Anchor.BottomRight => (
                screenBounds.Right - windowWidth - DefaultMargin,
                screenBounds.Bottom - windowHeight - 50
            ),
            _ => (
                screenBounds.Left + (screenBounds.Width - windowWidth) / 2,
                screenBounds.Bottom - windowHeight - 50
            )
        };
    }
}
