using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// Theme configuration loaded from JSON files
/// </summary>
public class ThemeConfig
{
    /// <summary>
    /// Theme name
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Theme version
    /// </summary>
    [JsonPropertyName("version")]
    public string Version { get; init; } = "1.0";

    /// <summary>
    /// Color definitions (hex format)
    /// </summary>
    [JsonPropertyName("colors")]
    public Dictionary<string, string> Colors { get; init; } = new();

    /// <summary>
    /// Typography settings (font sizes, etc.)
    /// </summary>
    [JsonPropertyName("typography")]
    public Dictionary<string, int> Typography { get; init; } = new();

    /// <summary>
    /// Spacing settings (padding, margins, etc.)
    /// </summary>
    [JsonPropertyName("spacing")]
    public Dictionary<string, object> Spacing { get; init; } = new();

    /// <summary>
    /// Default window configuration
    /// </summary>
    [JsonPropertyName("window")]
    public WindowConfig? Window { get; init; }

    /// <summary>
    /// Default position configuration
    /// </summary>
    [JsonPropertyName("position")]
    public PositionConfig? Position { get; init; }
}
