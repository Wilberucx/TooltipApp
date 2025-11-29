using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// Window-level configuration
/// </summary>
public class WindowConfig
{
    /// <summary>
    /// Whether window should be topmost
    /// </summary>
    [JsonPropertyName("topmost")]
    public bool Topmost { get; init; } = true;

    /// <summary>
    /// Whether window should allow click-through
    /// </summary>
    [JsonPropertyName("click_through")]
    public bool ClickThrough { get; init; } = true;

    /// <summary>
    /// Window opacity (0.0 to 1.0)
    /// </summary>
    [JsonPropertyName("opacity")]
    public double Opacity { get; init; } = 0.98;
}
