using System.Text.Json;
using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// Main tooltip command received via named pipe
/// </summary>
public class TooltipCommand
{
    /// <summary>
    /// Whether to show or hide the tooltip
    /// </summary>
    [JsonPropertyName("show")]
    [JsonConverter(typeof(BoolConverter))]
    public required bool Show { get; init; }

    /// <summary>
    /// Unique identifier for this tooltip window (allows multiple tooltips)
    /// </summary>
    [JsonPropertyName("id")]
    public string Id { get; init; } = "main";

    /// <summary>
    /// Title text (optional)
    /// </summary>
    [JsonPropertyName("title")]
    public string? Title { get; init; }

    /// <summary>
    /// Timeout in milliseconds (0 = persistent)
    /// </summary>
    [JsonPropertyName("timeout_ms")]
    public int TimeoutMs { get; init; } = 7000;

    // --- Content (mutually exclusive) ---

    /// <summary>
    /// List of key-description items
    /// </summary>
    [JsonPropertyName("items")]
    public List<TooltipItem>? Items { get; init; }

    /// <summary>
    /// Raw text content OR complex object (for lazy_ui mode)
    /// </summary>
    [JsonPropertyName("content")]
    public object? Content { get; init; }

    // --- Presentation (all optional, defaults from theme) ---

    /// <summary>
    /// Navigation hints displayed at bottom
    /// </summary>
    [JsonPropertyName("navigation")]
    public List<string>? Navigation { get; init; }

    /// <summary>
    /// Layout configuration (grid/list, columns)
    /// </summary>
    [JsonPropertyName("layout")]
    public LayoutConfig? Layout { get; init; }

    /// <summary>
    /// Style configuration (colors, fonts, spacing)
    /// </summary>
    [JsonPropertyName("style")]
    public StyleConfig? Style { get; init; }

    /// <summary>
    /// Position configuration (anchor, offsets, monitor)
    /// </summary>
    [JsonPropertyName("position")]
    public PositionConfig? Position { get; init; }

    /// <summary>
    /// Window configuration (topmost, click-through, opacity)
    /// </summary>
    [JsonPropertyName("window")]
    public WindowConfig? Window { get; init; }

    /// <summary>
    /// Animation configuration (type, duration, easing)
    /// </summary>
    [JsonPropertyName("animation")]
    public AnimationConfig? Animation { get; init; }

    // --- Legacy Support (deprecated) ---

    /// <summary>
    /// Legacy tooltip type preset (deprecated - use explicit properties instead)
    /// </summary>
    [JsonPropertyName("tooltip_type")]
    [Obsolete("Use explicit layout, position, and style properties instead")]
    public string? TooltipType { get; init; }

    /// <summary>
    /// Legacy layout field (deprecated - use Layout.Mode instead)
    /// </summary>
    [JsonPropertyName("layout_mode")]
    [Obsolete("Use Layout.Mode instead")]
    public string? LayoutMode { get; init; }

    /// <summary>
    /// Legacy columns field (deprecated - use Layout.Columns instead)
    /// </summary>
    [JsonPropertyName("columns")]
    [Obsolete("Use Layout.Columns instead")]
    public int? Columns { get; init; }

    /// <summary>
    /// Legacy topmost field (deprecated - use Window.Topmost instead)
    /// </summary>
    [JsonPropertyName("topmost")]
    [JsonConverter(typeof(NullableBoolConverter))]
    [Obsolete("Use Window.Topmost instead")]
    public bool? Topmost { get; init; }

    /// <summary>
    /// Legacy click_through field (deprecated - use Window.ClickThrough instead)
    /// </summary>
    [JsonPropertyName("click_through")]
    [JsonConverter(typeof(NullableBoolConverter))]
    [Obsolete("Use Window.ClickThrough instead")]
    public bool? ClickThrough { get; init; }

    /// <summary>
    /// Legacy opacity field (deprecated - use Window.Opacity instead)
    /// </summary>
    [JsonPropertyName("opacity")]
    [Obsolete("Use Window.Opacity instead")]
    public double? Opacity { get; init; }
}

/// <summary>
/// Individual tooltip item (key-description pair)
/// </summary>
public class TooltipItem
{
    /// <summary>
    /// Key or shortcut text
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// Description or action text
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// Optional per-item color (hex format)
    /// </summary>
    [JsonPropertyName("color")]
    public string? Color { get; init; }
}

/// <summary>
/// Style configuration for tooltip appearance
/// </summary>
public class StyleConfig
{
    // --- Colors (hex format: #RRGGBB or #AARRGGBB) ---

    [JsonPropertyName("background")]
    public string? Background { get; init; }

    [JsonPropertyName("text")]
    public string? Text { get; init; }

    [JsonPropertyName("border")]
    public string? Border { get; init; }

    [JsonPropertyName("accent_options")]
    public string? AccentOptions { get; init; }

    [JsonPropertyName("accent_navigation")]
    public string? AccentNavigation { get; init; }

    [JsonPropertyName("navigation_text")]
    public string? NavigationText { get; init; }

    // --- Typography ---

    [JsonPropertyName("title_font_size")]
    public double? TitleFontSize { get; init; }

    [JsonPropertyName("item_font_size")]
    public double? ItemFontSize { get; init; }

    [JsonPropertyName("navigation_font_size")]
    public double? NavigationFontSize { get; init; }

    [JsonPropertyName("font_family")]
    public string? FontFamily { get; init; }

    // --- Spacing ---

    [JsonPropertyName("border_thickness")]
    public double? BorderThickness { get; init; }

    [JsonPropertyName("corner_radius")]
    public double? CornerRadius { get; init; }

    /// <summary>
    /// Padding: [left, top, right, bottom]
    /// </summary>
    [JsonPropertyName("padding")]
    public double[]? Padding { get; init; }

    // --- Constraints ---

    [JsonPropertyName("max_width")]
    public double? MaxWidth { get; init; }

    [JsonPropertyName("max_height")]
    public double? MaxHeight { get; init; }
}

/// <summary>
/// Position configuration for tooltip placement
/// </summary>
public class PositionConfig
{
    /// <summary>
    /// Anchor position on screen
    /// </summary>
    [JsonPropertyName("anchor")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Anchor Anchor { get; init; } = Anchor.BottomRight;

    /// <summary>
    /// Horizontal offset from anchor position
    /// </summary>
    [JsonPropertyName("offset_x")]
    public int OffsetX { get; init; } = 0;

    /// <summary>
    /// Vertical offset from anchor position
    /// </summary>
    [JsonPropertyName("offset_y")]
    public int OffsetY { get; init; } = 0;

    /// <summary>
    /// Absolute X position (overrides anchor)
    /// </summary>
    [JsonPropertyName("x")]
    public int? X { get; init; }

    /// <summary>
    /// Absolute Y position (overrides anchor)
    /// </summary>
    [JsonPropertyName("y")]
    public int? Y { get; init; }

    /// <summary>
    /// Monitor index for multi-monitor support (0-based)
    /// </summary>
    [JsonPropertyName("monitor")]
    public int? Monitor { get; init; }
}

/// <summary>
/// Custom JSON converter for boolean values (handles 0/1, "true"/"false", true/false)
/// </summary>
public class BoolConverter : JsonConverter<bool>
{
    public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.Number => reader.GetInt32() != 0,
            JsonTokenType.String => bool.Parse(reader.GetString()!),
            _ => false
        };
    }

    public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
    {
        writer.WriteBooleanValue(value);
    }
}

/// <summary>
/// Custom JSON converter for nullable boolean values
/// </summary>
public class NullableBoolConverter : JsonConverter<bool?>
{
    public override bool? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.True => true,
            JsonTokenType.False => false,
            JsonTokenType.Number => reader.GetInt32() != 0,
            JsonTokenType.String => bool.Parse(reader.GetString()!),
            JsonTokenType.Null => null,
            _ => null
        };
    }

    public override void Write(Utf8JsonWriter writer, bool? value, JsonSerializerOptions options)
    {
        if (value.HasValue)
            writer.WriteBooleanValue(value.Value);
        else
            writer.WriteNullValue();
    }
}
