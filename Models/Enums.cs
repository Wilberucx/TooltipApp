namespace TooltipApp.Models;

/// <summary>
/// Anchor positions for tooltip placement on screen
/// </summary>
public enum Anchor
{
    TopLeft,
    TopCenter,
    TopRight,
    CenterLeft,
    Center,
    CenterRight,
    BottomLeft,
    BottomCenter,
    BottomRight
}

/// <summary>
/// Layout mode for tooltip items
/// </summary>
public enum LayoutMode
{
    Grid,
    List
}

/// <summary>
/// Animation types for tooltip show/hide
/// </summary>
public enum AnimationType
{
    None,
    Fade,
    SlideLeft,
    SlideRight,
    SlideUp,
    SlideDown
}

/// <summary>
/// Easing functions for animations
/// </summary>
public enum EasingFunction
{
    Linear,
    EaseIn,
    EaseOut,
    EaseInOut,
    Bounce
}
