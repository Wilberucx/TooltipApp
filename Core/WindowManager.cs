using System.Windows;
using Microsoft.Extensions.Logging;
using TooltipApp.Models;

namespace TooltipApp.Core;

/// <summary>
/// Manages multiple tooltip windows by ID
/// </summary>
public class WindowManager
{
    private readonly ILogger _logger;
    private readonly Dictionary<string, MainWindow> _windows = new();
    private readonly object _lock = new();

    public WindowManager(ILogger logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Process a tooltip command (show or hide)
    /// </summary>
    public void ProcessCommand(TooltipCommand command)
    {
        lock (_lock)
        {
            var id = string.IsNullOrEmpty(command.Id) ? "main" : command.Id.ToLower();

            if (!command.Show)
            {
                HideWindow(id);
                return;
            }

            ShowWindow(id, command);
        }
    }

    /// <summary>
    /// Show or update a tooltip window
    /// </summary>
    private void ShowWindow(string id, TooltipCommand command)
    {
        if (!_windows.TryGetValue(id, out var window))
        {
            // Create new window
            window = new MainWindow();
            window.Closed += (s, e) =>
            {
                lock (_lock)
                {
                    _windows.Remove(id);
                    _logger.LogDebug("Window closed: {Id}", id);
                }
            };

            _windows[id] = window;
            _logger.LogDebug("Window created: {Id}", id);
        }

        // Update window with command
        window.UpdateUI(command);
    }

    /// <summary>
    /// Hide a tooltip window by ID
    /// </summary>
    private void HideWindow(string id)
    {
        if (_windows.TryGetValue(id, out var window))
        {
            window.Hide();
            _logger.LogDebug("Window hidden: {Id}", id);
        }
    }

    /// <summary>
    /// Close all windows
    /// </summary>
    public void CloseAll()
    {
        lock (_lock)
        {
            foreach (var window in _windows.Values)
            {
                window.Close();
            }
            _windows.Clear();
            _logger.LogInformation("All windows closed");
        }
    }

    /// <summary>
    /// Get count of active windows
    /// </summary>
    public int GetActiveWindowCount()
    {
        lock (_lock)
        {
            return _windows.Count;
        }
    }
}
