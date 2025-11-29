using System.IO;
using System.IO.Pipes;
using System.Text;
using Microsoft.Extensions.Logging;

namespace TooltipApp.Core;

/// <summary>
/// Named pipe server for receiving tooltip commands from AutoHotkey
/// </summary>
public class PipeServer
{
    private const string PipeName = "TooltipPipe";
    private readonly ILogger _logger;
    private readonly CommandProcessor _processor;
    private CancellationTokenSource? _cancellationTokenSource;
    private Task? _serverTask;

    public PipeServer(ILogger logger, CommandProcessor processor)
    {
        _logger = logger;
        _processor = processor;
    }

    /// <summary>
    /// Start the pipe server
    /// </summary>
    public void Start()
    {
        if (_serverTask != null)
        {
            _logger.LogWarning("Pipe server already running");
            return;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        _serverTask = Task.Run(() => RunServerAsync(_cancellationTokenSource.Token));
        _logger.LogInformation("Pipe server started on pipe: {PipeName}", PipeName);
    }

    /// <summary>
    /// Stop the pipe server
    /// </summary>
    public void Stop()
    {
        if (_cancellationTokenSource == null) return;

        _cancellationTokenSource.Cancel();
        _serverTask?.Wait(TimeSpan.FromSeconds(5));
        _cancellationTokenSource.Dispose();
        _cancellationTokenSource = null;
        _serverTask = null;
        _logger.LogInformation("Pipe server stopped");
    }

    private async Task RunServerAsync(CancellationToken cancellationToken)
    {
        // Start multiple concurrent listeners to handle bursts of requests
        // This prevents "All pipe instances are busy" (Error 231)
        const int ConcurrentListeners = 5;
        var listenerTasks = new List<Task>();

        for (int i = 0; i < ConcurrentListeners; i++)
        {
            listenerTasks.Add(RunSingleListenerAsync(i, cancellationToken));
        }

        // Wait for all listeners to complete (which happens on cancellation)
        await Task.WhenAll(listenerTasks);
    }

    private async Task RunSingleListenerAsync(int listenerId, CancellationToken cancellationToken)
    {
        _logger.LogDebug("Pipe listener {Id} started", listenerId);

        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                // Create a new pipe instance for each connection attempt
                // NamedPipeServerStream is IDisposable, so we must ensure it's disposed
                await using var server = new NamedPipeServerStream(
                    PipeName,
                    PipeDirection.In,
                    NamedPipeServerStream.MaxAllowedServerInstances,
                    PipeTransmissionMode.Byte,
                    PipeOptions.Asynchronous);

                // Wait for a client to connect
                await server.WaitForConnectionAsync(cancellationToken);

                // Process the connection
                // We read the entire message and then close the connection
                // This is a short-lived connection model
                using (var reader = new StreamReader(server, Encoding.UTF8, leaveOpen: true))
                {
                    var json = await reader.ReadToEndAsync(cancellationToken);

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        _logger.LogDebug("Listener {Id} received command", listenerId);
                        
                        // Process in background to release the pipe immediately? 
                        // No, we want to ensure we read everything before closing.
                        // But processing can happen asynchronously.
                        _ = _processor.ProcessCommandAsync(json);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (IOException ex)
            {
                // Pipe broken or disconnected is normal
                // Also happens when all pipe instances are busy
                _logger.LogWarning("Pipe listener {Id} IO error: {Message}", listenerId, ex.Message);
                
                // Add delay to prevent tight loop when pipes are busy
                await Task.Delay(100, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Pipe listener {Id} error", listenerId);
                await Task.Delay(100, cancellationToken); // Prevent tight loop on error
            }
        }

        _logger.LogDebug("Pipe listener {Id} stopped", listenerId);
    }
}
