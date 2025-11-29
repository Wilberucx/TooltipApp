using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// Animation configuration for tooltip show/hide
/// </summary>
public class AnimationConfig
{
    /// <summary>
    /// Type of animation
    /// </summary>
    [JsonPropertyName("type")]
    [JsonConverter(typeof(AnimationTypeConverter))]
    public AnimationType Type { get; init; } = AnimationType.Fade;

    /// <summary>
    /// Animation duration in milliseconds
    /// </summary>
    [JsonPropertyName("duration_ms")]
    public int DurationMs { get; init; } = 200;

    /// <summary>
    /// Easing function for animation
    /// </summary>
    [JsonPropertyName("easing")]
    [JsonConverter(typeof(EasingFunctionConverter))]
    public EasingFunction Easing { get; init; } = EasingFunction.EaseOut;
}
