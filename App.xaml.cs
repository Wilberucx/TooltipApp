using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using TooltipApp.Models;

namespace TooltipApp
{
    public partial class App : Application
    {
        private const string PipeName = "TooltipPipe";
        private CancellationTokenSource _cancellationTokenSource = new();
        private Dictionary<string, MainWindow> _windows = new();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            StartPipeServer();
        }

        private async void StartPipeServer()
        {
            while (!_cancellationTokenSource.Token.IsCancellationRequested)
            {
                try
                {
                    using var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                    await server.WaitForConnectionAsync(_cancellationTokenSource.Token);

                    using var reader = new StreamReader(server);
                    var json = await reader.ReadToEndAsync();

                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        try 
                        {
                            File.AppendAllText("debug.log", $"[{DateTime.Now}] Received: {json}\n");
                        }
                        catch { /* Ignore logging errors */ }
                        
                        ProcessCommand(json);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    try
                    {
                        File.AppendAllText("debug.log", $"[{DateTime.Now}] Pipe Error: {ex}\n");
                    }
                    catch { }
                    
                    System.Diagnostics.Debug.WriteLine($"Pipe error: {ex.Message}");
                    await Task.Delay(100); // Prevent tight loop on error
                }
            }
        }

        private void ProcessCommand(string json)
        {
            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var command = JsonSerializer.Deserialize<TooltipCommand>(json, options);

                if (command != null)
                {
                    Dispatcher.Invoke(() => DispatchToWindow(command));
                }
            }
            catch (Exception ex)
            {
                try
                {
                    File.AppendAllText("debug.log", $"[{DateTime.Now}] JSON Error: {ex}\n");
                }
                catch { }
                System.Diagnostics.Debug.WriteLine($"JSON error: {ex.Message}");
            }
        }

        private void DispatchToWindow(TooltipCommand command)
        {
            string id = string.IsNullOrEmpty(command.Id) ? "main" : command.Id.ToLower();
            
            try
            {
                File.AppendAllText("debug.log", $"[{DateTime.Now}] Dispatching to ID: {id}, Show: {command.Show}\n");
            }
            catch { }

            if (!_windows.ContainsKey(id))
            {
                // Create new window if it doesn't exist
                var newWindow = new MainWindow();
                newWindow.Closed += (s, e) => _windows.Remove(id);
                _windows[id] = newWindow;
            }

            var window = _windows[id];
            window.UpdateUI(command);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _cancellationTokenSource.Cancel();
            base.OnExit(e);
        }
    }
}