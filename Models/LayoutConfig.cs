using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// Configuration for tooltip layout
/// </summary>
public class LayoutConfig
{
    /// <summary>
    /// Layout mode: Grid or List
    /// </summary>
    [JsonPropertyName("mode")]
    [JsonConverter(typeof(LayoutModeConverter))]
    public LayoutMode Mode { get; init; } = LayoutMode.List;

    /// <summary>
    /// Number of columns (applies when Mode = Grid)
    /// </summary>
    [JsonPropertyName("columns")]
    public int Columns { get; init; } = 1;
}
