using System.Text.Json;
using System.Windows;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;

namespace TooltipApp.Core;

/// <summary>
/// Processes incoming JSON commands and dispatches to window manager
/// </summary>
public class CommandProcessor
{
    private readonly ILogger _logger;
    private readonly WindowManager _windowManager;
    private readonly JsonSerializerOptions _jsonOptions;

    public CommandProcessor(ILogger logger, WindowManager windowManager)
    {
        _logger = logger;
        _windowManager = windowManager;
        
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            AllowTrailingCommas = true,
            ReadCommentHandling = JsonCommentHandling.Skip
        };
    }

    /// <summary>
    /// Process a JSON command string
    /// </summary>
    public async Task ProcessCommandAsync(string json)
    {
        try
        {
            var command = JsonSerializer.Deserialize<TooltipCommand>(json, _jsonOptions);

            if (command == null)
            {
                _logger.LogWarning("Failed to deserialize command: null result");
                return;
            }

            // Migrate legacy fields to new structure
            command = MigrateLegacyCommand(command);

            // Dispatch to UI thread
            await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
            {
                _windowManager.ProcessCommand(command);
            });

            _logger.LogInformation("Command processed: ID={Id}, Show={Show}", command.Id, command.Show);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON deserialization error: {Message}", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Command processing error");
        }
    }

    /// <summary>
    /// Migrate legacy command fields to new structure for backward compatibility
    /// </summary>
    private TooltipCommand MigrateLegacyCommand(TooltipCommand command)
    {
        // If using new structure, no migration needed
        if (command.Layout != null || command.Window != null || command.Animation != null)
        {
            return command;
        }

        // Migrate legacy fields
        var layout = command.Layout;
        var window = command.Window;
        var position = command.Position;

        // Migrate layout fields
        if (command.LayoutMode != null || command.Columns.HasValue)
        {
            layout = new LayoutConfig
            {
                Mode = command.LayoutMode?.ToLower() == "grid" ? LayoutMode.Grid : LayoutMode.List,
                Columns = command.Columns ?? 1
            };
        }

        // Migrate window fields
        if (command.Topmost.HasValue || command.ClickThrough.HasValue || command.Opacity.HasValue)
        {
            window = new WindowConfig
            {
                Topmost = command.Topmost ?? true,
                ClickThrough = command.ClickThrough ?? true,
                Opacity = command.Opacity ?? 0.98
            };
        }

        // Migrate tooltip_type presets
        if (!string.IsNullOrEmpty(command.TooltipType))
        {
            (layout, position, window) = MigrateTooltipType(command.TooltipType, layout, position, window);
        }

        // Create new command with migrated values
        return new TooltipCommand
        {
            Show = command.Show,
            Id = command.Id,
            Title = command.Title,
            TimeoutMs = command.TimeoutMs,
            Items = command.Items,
            Content = command.Content,
            Navigation = command.Navigation,
            Layout = layout,
            Style = command.Style,
            Position = position,
            Window = window,
            Animation = command.Animation
        };
    }

    /// <summary>
    /// Migrate legacy tooltip_type to new configuration
    /// </summary>
    private (LayoutConfig?, PositionConfig?, WindowConfig?) MigrateTooltipType(
        string tooltipType,
        LayoutConfig? layout,
        PositionConfig? position,
        WindowConfig? window)
    {
        return tooltipType.ToLower() switch
        {
            "leader" => (
                new LayoutConfig { Mode = LayoutMode.Grid, Columns = 4 },
                new PositionConfig { Anchor = Anchor.BottomCenter },
                window
            ),
            "status_persistent" => (
                layout,
                new PositionConfig { Anchor = Anchor.BottomRight },
                new WindowConfig { Topmost = true, ClickThrough = true, Opacity = 0.98 }
            ),
            "sidebar_right" => (
                layout,
                new PositionConfig { Anchor = Anchor.CenterRight },
                window
            ),
            "bottom_right_list" => (
                new LayoutConfig { Mode = LayoutMode.List, Columns = 1 },
                new PositionConfig { Anchor = Anchor.BottomRight },
                window
            ),
            "text_block" or "lazy_ui" => (
                new LayoutConfig { Mode = LayoutMode.List, Columns = 1 },
                position,
                window
            ),
            _ => (layout, position, window)
        };
    }
}
