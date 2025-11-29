using System.Windows;
using System.Windows.Media.Animation;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;

namespace TooltipApp.Services;

/// <summary>
/// Creates WPF animations with easing functions
/// </summary>
public class AnimationService
{
    private readonly ILogger _logger;

    public AnimationService(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Create show animation for a window
    /// </summary>
    public void AnimateShow(Window window, AnimationConfig? config, double targetOpacity = 1.0)
    {
        _logger.LogDebug("AnimateShow called: config is {ConfigNull}, TargetOpacity={Opacity}", 
            config == null ? "NULL" : "NOT NULL", targetOpacity);
        
        // If no animation config provided, just show the window
        if (config == null)
        {
            _logger.LogDebug("Setting opacity to {Opacity} (no animation config)", targetOpacity);
            window.Opacity = targetOpacity;
            return;
        }

        _logger.LogDebug("Animation Type: {Type}", config.Type);
        
        if (config.Type == AnimationType.None)
        {
            _logger.LogDebug("Setting opacity to {Opacity} (AnimationType.None)", targetOpacity);
            window.Opacity = targetOpacity;
            return;
        }

        var duration = TimeSpan.FromMilliseconds(config.DurationMs);
        var easing = GetEasingFunction(config.Easing);

        switch (config.Type)
        {
            case AnimationType.Fade:
                AnimateFade(window, 0, targetOpacity, duration, easing);
                break;

            case AnimationType.SlideUp:
                // Start below (positive offset), move up to 0
                AnimateSlide(window, 0, 50, targetOpacity, duration, easing);
                break;

            case AnimationType.SlideDown:
                // Start above (negative offset), move down to 0
                AnimateSlide(window, 0, -50, targetOpacity, duration, easing);
                break;

            case AnimationType.SlideLeft:
                // Start right (positive offset), move left to 0
                AnimateSlide(window, 50, 0, targetOpacity, duration, easing);
                break;

            case AnimationType.SlideRight:
                // Start left (negative offset), move right to 0
                AnimateSlide(window, -50, 0, targetOpacity, duration, easing);
                break;

            default:
                // Fallback: just show the window
                _logger.LogDebug("Setting opacity to {Opacity} (default fallback)", targetOpacity);
                window.Opacity = targetOpacity;
                break;
        }

        _logger.LogDebug("Show animation: Type={Type}, Duration={Duration}ms", config.Type, config.DurationMs);
    }

    /// <summary>
    /// Create hide animation for a window
    /// </summary>
    public void AnimateHide(Window window, AnimationConfig? config, EventHandler? onComplete = null)
    {
        config ??= new AnimationConfig();

        if (config.Type == AnimationType.None)
        {
            window.Visibility = Visibility.Hidden;
            onComplete?.Invoke(window, EventArgs.Empty);
            return;
        }

        var duration = TimeSpan.FromMilliseconds(Math.Min(config.DurationMs, 150)); // Faster hide
        var easing = GetEasingFunction(EasingFunction.EaseIn);

        var animation = new DoubleAnimation(window.Opacity, 0, duration)
        {
            EasingFunction = easing
        };

        if (onComplete != null)
        {
            animation.Completed += onComplete;
        }
        else
        {
            animation.Completed += (s, e) => window.Visibility = Visibility.Hidden;
        }

        window.BeginAnimation(UIElement.OpacityProperty, animation);

        _logger.LogDebug("Hide animation started");
    }

    /// <summary>
    /// Animate fade
    /// </summary>
    private void AnimateFade(Window window, double from, double to, TimeSpan duration, IEasingFunction easing)
    {
        var animation = new DoubleAnimation(from, to, duration)
        {
            EasingFunction = easing
        };

        window.BeginAnimation(UIElement.OpacityProperty, animation);
    }

    /// <summary>
    /// Animate slide (using RenderTransform)
    /// </summary>
    private void AnimateSlide(Window window, double offsetX, double offsetY, double targetOpacity, TimeSpan duration, IEasingFunction easing)
    {
        // Store original position
        var originalLeft = window.Left;
        var originalTop = window.Top;

        // Set starting position
        window.Left = originalLeft + offsetX;
        window.Top = originalTop + offsetY;
        window.Opacity = 0;

        // Animate to original position
        var leftAnimation = new DoubleAnimation(window.Left, originalLeft, duration)
        {
            EasingFunction = easing
        };

        var topAnimation = new DoubleAnimation(window.Top, originalTop, duration)
        {
            EasingFunction = easing
        };

        var fadeAnimation = new DoubleAnimation(0, targetOpacity, duration)
        {
            EasingFunction = easing
        };

        window.BeginAnimation(Window.LeftProperty, leftAnimation);
        window.BeginAnimation(Window.TopProperty, topAnimation);
        window.BeginAnimation(UIElement.OpacityProperty, fadeAnimation);
    }

    /// <summary>
    /// Get WPF easing function from enum
    /// </summary>
    private IEasingFunction GetEasingFunction(EasingFunction easing)
    {
        return easing switch
        {
            EasingFunction.EaseIn => new QuadraticEase { EasingMode = EasingMode.EaseIn },
            EasingFunction.EaseOut => new QuadraticEase { EasingMode = EasingMode.EaseOut },
            EasingFunction.EaseInOut => new QuadraticEase { EasingMode = EasingMode.EaseInOut },
            EasingFunction.Bounce => new BounceEase { EasingMode = EasingMode.EaseOut },
            _ => new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };
    }
}
