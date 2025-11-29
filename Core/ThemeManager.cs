using System.IO;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;

namespace TooltipApp.Core;

/// <summary>
/// Manages theme loading and hot-reload
/// </summary>
public class ThemeManager
{
    private readonly ILogger _logger;
    private ThemeConfig? _currentTheme;
    private FileSystemWatcher? _watcher;

    public ThemeManager(ILogger logger)
    {
        _logger = logger;
        LoadDefaultTheme();
    }

    /// <summary>
    /// Get the current theme
    /// </summary>
    public ThemeConfig CurrentTheme => _currentTheme ?? GetDefaultTheme();

    /// <summary>
    /// Load theme from JSON file
    /// </summary>
    public bool LoadTheme(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                _logger.LogWarning("Theme file not found: {Path}", filePath);
                return false;
            }

            var json = File.ReadAllText(filePath);
            var theme = JsonSerializer.Deserialize<ThemeConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (theme == null)
            {
                _logger.LogWarning("Failed to deserialize theme: {Path}", filePath);
                return false;
            }

            _currentTheme = theme;
            _logger.LogInformation("Theme loaded: {Name} v{Version}", theme.Name, theme.Version);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading theme: {Path}", filePath);
            return false;
        }
    }

    /// <summary>
    /// Enable hot-reload for a theme file
    /// </summary>
    public void EnableHotReload(string filePath)
    {
        try
        {
            var directory = Path.GetDirectoryName(filePath);
            var fileName = Path.GetFileName(filePath);

            if (string.IsNullOrEmpty(directory) || string.IsNullOrEmpty(fileName))
            {
                _logger.LogWarning("Invalid theme file path: {Path}", filePath);
                return;
            }

            _watcher = new FileSystemWatcher(directory, fileName)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size
            };

            _watcher.Changed += (s, e) =>
            {
                // Debounce multiple events
                Task.Delay(500).ContinueWith(_ =>
                {
                    _logger.LogInformation("Theme file changed, reloading...");
                    LoadTheme(filePath);
                });
            };

            _watcher.EnableRaisingEvents = true;
            _logger.LogInformation("Hot-reload enabled for: {Path}", filePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enabling hot-reload");
        }
    }

    /// <summary>
    /// Load default theme
    /// </summary>
    private void LoadDefaultTheme()
    {
        _currentTheme = GetDefaultTheme();
        _logger.LogInformation("Default theme loaded");
    }

    /// <summary>
    /// Get default theme configuration
    /// </summary>
    private static ThemeConfig GetDefaultTheme()
    {
        return new ThemeConfig
        {
            Name = "Default Dark",
            Version = "1.0",
            Colors = new Dictionary<string, string>
            {
                { "background", "#1e1e1e" },
                { "text", "#ffffff" },
                { "border", "#333333" },
                { "accent_options", "#dbd6b9" },
                { "accent_navigation", "#2d2d2d" },
                { "navigation_text", "#888888" }
            },
            Typography = new Dictionary<string, int>
            {
                { "title_font_size", 14 },
                { "item_font_size", 12 },
                { "navigation_font_size", 11 }
            },
            Spacing = new Dictionary<string, object>
            {
                { "border_thickness", 1 },
                { "corner_radius", 8 },
                { "padding", new[] { 16, 16, 16, 16 } }
            },
            Window = new WindowConfig
            {
                Topmost = true,
                ClickThrough = true,
                Opacity = 0.98
            },
            Position = new PositionConfig
            {
                Anchor = Anchor.BottomCenter,
                OffsetX = 0,
                OffsetY = -50
            }
        };
    }

    /// <summary>
    /// Dispose resources
    /// </summary>
    public void Dispose()
    {
        _watcher?.Dispose();
    }
}
