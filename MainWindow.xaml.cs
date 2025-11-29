using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Text.Json;
using TooltipApp.Models;

namespace TooltipApp
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _hideTimer;

        // Default Colors
        private const string DefaultBackground = "#1e1e1e";
        private const string DefaultBorder = "#333333";
        private const string DefaultText = "#ffffff";
        private const string DefaultAccentOptions = "#dbd6b9";
        private const string DefaultAccentNavigation = "#2d2d2d";
        private const string DefaultNavigationText = "#888888";

        public MainWindow()
        {
            InitializeComponent();
            _hideTimer = new DispatcherTimer();
            InitializeWindow();
        }

        private void InitializeWindow()
        {
            this.Visibility = Visibility.Hidden;
            _hideTimer.Tick += (s, e) => HideTooltip();
        }

        public void UpdateUI(TooltipCommand command)
        {
            if (!command.Show)
            {
                HideTooltip();
                return;
            }

            // --- 1. Apply Window Styles ---
            var style = command.Style ?? new TooltipStyle();
            
            MainBorder.Background = BrushFromHex(style.Background, DefaultBackground);
            MainBorder.BorderBrush = BrushFromHex(style.Border, DefaultBorder);
            MainBorder.BorderThickness = new Thickness(style.BorderThickness ?? 1);
            MainBorder.CornerRadius = new CornerRadius(style.CornerRadius ?? 8);
            
            if (style.Padding != null && style.Padding.Length == 4)
                MainBorder.Padding = new Thickness(style.Padding[0], style.Padding[1], style.Padding[2], style.Padding[3]);
            else
                MainBorder.Padding = new Thickness(16);

            if (style.MaxWidth.HasValue) this.MaxWidth = style.MaxWidth.Value;
            if (style.MaxHeight.HasValue) this.MaxHeight = style.MaxHeight.Value;

            // --- 2. Update Title ---
            TitleText.Text = command.Title?.ToUpper();
            TitleText.Visibility = string.IsNullOrEmpty(command.Title) ? Visibility.Collapsed : Visibility.Visible;
            TitleText.Foreground = BrushFromHex(style.Text, DefaultText);
            TitleText.FontSize = style.TitleFontSize ?? 14;

            // --- 3. Update Items or Content ---
            if (command.TooltipType == "lazy_ui")
            {
                StandardUiContainer.Visibility = Visibility.Collapsed;
                LazyUiContainer.Visibility = Visibility.Visible;
                UpdateLazyUi(command);
            }
            else if (command.TooltipType == "text_block")
            {
                StandardUiContainer.Visibility = Visibility.Visible;
                LazyUiContainer.Visibility = Visibility.Collapsed;

                ItemsContainer.Visibility = Visibility.Collapsed;
                ContentText.Visibility = Visibility.Visible;

                ContentText.Text = command.Content?.ToString() ?? "";
                ContentText.Foreground = BrushFromHex(style.Text, DefaultText);
                ContentText.FontSize = style.ItemFontSize ?? 12;

                if (!string.IsNullOrEmpty(style.FontFamily))
                {
                    try { ContentText.FontFamily = new FontFamily(style.FontFamily); } catch { }
                }
                else
                {
                    ContentText.FontFamily = new FontFamily("Consolas");
                }
            }

            else
            {
                StandardUiContainer.Visibility = Visibility.Visible;
                LazyUiContainer.Visibility = Visibility.Collapsed;

                ItemsContainer.Visibility = Visibility.Visible;
                ContentText.Visibility = Visibility.Collapsed;

                ItemsContainer.Children.Clear();
                if (command.Items != null)
                {
                    foreach (var item in command.Items)
                    {
                        var panel = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 24, 4) };
                        
                        var keyBlock = new TextBlock
                        {
                            Text = item.Key,
                            FontWeight = FontWeights.Bold,
                            FontFamily = new FontFamily("Consolas"),
                            Width = 25,
                            Foreground = BrushFromHex(item.Color ?? style.AccentOptions, DefaultAccentOptions),
                            FontSize = style.ItemFontSize ?? 12
                        };

                        var descBlock = new TextBlock
                        {
                            Text = item.Description,
                            Foreground = BrushFromHex(style.Text, DefaultText),
                            FontSize = style.ItemFontSize ?? 12,
                            Opacity = 0.9
                        };

                        panel.Children.Add(keyBlock);
                        panel.Children.Add(descBlock);
                        ItemsContainer.Children.Add(panel);
                    }
                }
            }

            // --- 4. Update Navigation ---
            NavContainer.Children.Clear();
            NavContainer.Visibility = Visibility.Collapsed;
            if (command.Navigation != null && command.Navigation.Count > 0)
            {
                NavContainer.Visibility = Visibility.Visible;
                foreach (var navItem in command.Navigation)
                {
                    var border = new Border
                    {
                        Background = BrushFromHex(style.AccentNavigation, DefaultAccentNavigation),
                        CornerRadius = new CornerRadius(4),
                        Margin = new Thickness(4, 0, 4, 0),
                        Padding = new Thickness(6, 2, 6, 2)
                    };

                    var textBlock = new TextBlock
                    {
                        Text = navItem,
                        Foreground = BrushFromHex(style.NavigationText, DefaultNavigationText),
                        FontSize = style.NavigationFontSize ?? 11
                    };

                    border.Child = textBlock;
                    NavContainer.Children.Add(border);
                }
            }

            // --- 5. Show and Position ---
            this.Visibility = Visibility.Visible;
            this.Opacity = 0;
            
            this.UpdateLayout(); // Force layout to get actual size
            PositionWindow(command.Position);

            // Animate In
            var anim = new System.Windows.Media.Animation.DoubleAnimation(0, command.Opacity ?? 1.0, TimeSpan.FromMilliseconds(150));
            this.BeginAnimation(OpacityProperty, anim);

            // Timeout
            _hideTimer.Stop();
            if (command.TimeoutMs > 0)
            {
                _hideTimer.Interval = TimeSpan.FromMilliseconds(command.TimeoutMs);
                _hideTimer.Start();
            }
        }

        private void PositionWindow(TooltipPosition? pos)
        {
            double screenW = SystemParameters.PrimaryScreenWidth;
            double screenH = SystemParameters.PrimaryScreenHeight;
            double windowW = this.ActualWidth;
            double windowH = this.ActualHeight;

            double left = (screenW - windowW) / 2;
            double top = screenH - windowH - 100;

            string anchor = pos?.Anchor?.ToLower() ?? "bottom_center";
            
            // Base Position
            switch (anchor)
            {
                case "top_left":
                    left = 20;
                    top = 20;
                    break;
                case "top_center":
                    left = (screenW - windowW) / 2;
                    top = 20;
                    break;
                case "top_right":
                    left = screenW - windowW - 20;
                    top = 20;
                    break;
                case "center_left":
                    left = 20;
                    top = (screenH - windowH) / 2;
                    break;
                case "center":
                    left = (screenW - windowW) / 2;
                    top = (screenH - windowH) / 2;
                    break;
                case "center_right":
                    left = screenW - windowW - 20;
                    top = (screenH - windowH) / 2;
                    break;
                case "bottom_left":
                    left = 20;
                    top = screenH - windowH - 50;
                    break;
                case "bottom_right":
                    left = screenW - windowW - 20;
                    top = screenH - windowH - 50;
                    break;
                case "manual":
                    left = pos?.X ?? left;
                    top = pos?.Y ?? top;
                    break;
                case "bottom_center":
                default:
                    left = (screenW - windowW) / 2;
                    top = screenH - windowH - 50;
                    break;
            }

            // Apply Offsets
            if (pos != null)
            {
                left += pos.OffsetX ?? 0;
                top += pos.OffsetY ?? 0;
            }

            this.Left = left;
            this.Top = top;
        }

        private void HideTooltip()
        {
            var anim = new System.Windows.Media.Animation.DoubleAnimation(this.Opacity, 0, TimeSpan.FromMilliseconds(100));
            anim.Completed += (s, e) => this.Visibility = Visibility.Hidden;
            this.BeginAnimation(OpacityProperty, anim);
            _hideTimer.Stop();
        }

        private void UpdateLazyUi(TooltipCommand command)
        {
            LazyUiContent? content = null;

            try
            {
                if (command.Content is JsonElement element)
                {
                    content = JsonSerializer.Deserialize<LazyUiContent>(element.GetRawText());
                }
                else if (command.Content is string jsonString)
                {
                    content = JsonSerializer.Deserialize<LazyUiContent>(jsonString);
                }
            }
            catch { }

            if (content == null) return;

            // Apply Settings (Density, Font Size)
            ApplyLazySettings(content.Settings);

            // Apply Theme (Colors)
            var themeColors = ApplyLazyTheme(content.Theme);

            // Header
            LazyTitle.Text = content.Title;
            LazyStatsText.Text = $"Loaded: {content.Stats.Loaded}/{content.Stats.Total} ({content.Stats.Time})";
            
            // Status Badge
            LazyStatusText.Text = content.Status.ToUpper();
            LazyStatusBadge.Background = GetColorFromTheme(themeColors, content.Status, "#565f89");

            // Sections
            foreach (var section in content.Sections)
            {
                foreach (var item in section.Items)
                {
                    item.StatusColor = GetColorFromTheme(themeColors, item.Status, "#565f89");
                }
            }
            LazySectionsList.ItemsSource = content.Sections;

            // Logs
            foreach (var log in content.Logs)
            {
                log.LevelColor = GetColorFromTheme(themeColors, log.Level, "#ffffff");
            }
            LazyLogsList.ItemsSource = content.Logs;

            // Actions
            LazyActionsList.ItemsSource = content.Actions;
        }

        private void ApplyLazySettings(LazySettings settings)
        {
            // Density
            double sectionBottomMargin = 16;
            double itemMargin = 2;
            double logMargin = 2;

            switch (settings.Density.ToLower())
            {
                case "compact":
                    sectionBottomMargin = 8;
                    itemMargin = 0;
                    logMargin = 0;
                    break;
                case "relaxed":
                    sectionBottomMargin = 24;
                    itemMargin = 6;
                    logMargin = 4;
                    break;
                case "normal":
                default:
                    break;
            }

            this.Resources["SectionMargin"] = new Thickness(0, 0, 0, sectionBottomMargin);
            this.Resources["ItemMargin"] = new Thickness(0, itemMargin, 0, itemMargin);
            this.Resources["LogMargin"] = new Thickness(0, logMargin, 0, logMargin);

            // Font Size
            this.Resources["ItemFontSize"] = settings.FontSize;
            this.Resources["LogFontSize"] = Math.Max(10, settings.FontSize - 1);
        }

        private Dictionary<string, Brush> ApplyLazyTheme(Dictionary<string, string> theme)
        {
            var colors = new Dictionary<string, Brush>();
            
            // Default mappings
            var defaults = new Dictionary<string, string>
            {
                { "clean", "#9ece6a" },
                { "loaded", "#9ece6a" },
                { "success", "#9ece6a" },
                { "working", "#e0af68" },
                { "pending", "#e0af68" },
                { "warning", "#e0af68" },
                { "error", "#f7768e" },
                { "disabled", "#565f89" },
                { "info", "#7aa2f7" }
            };

            // Merge defaults with user theme
            foreach (var kvp in defaults)
            {
                colors[kvp.Key] = BrushFromHex(theme.ContainsKey(kvp.Key) ? theme[kvp.Key] : kvp.Value, kvp.Value);
            }

            // Add any extra user keys
            foreach (var kvp in theme)
            {
                if (!colors.ContainsKey(kvp.Key))
                {
                    colors[kvp.Key] = BrushFromHex(kvp.Value, "#ffffff");
                }
            }

            return colors;
        }

        private Brush GetColorFromTheme(Dictionary<string, Brush> themeColors, string key, string fallbackHex)
        {
            if (string.IsNullOrEmpty(key)) return BrushFromHex(fallbackHex, fallbackHex);
            
            var lowerKey = key.ToLower();
            if (themeColors.TryGetValue(lowerKey, out var brush))
            {
                return brush;
            }
            return BrushFromHex(fallbackHex, fallbackHex);
        }

        private Brush BrushFromHex(string? hex, string fallback)
        {
            try
            {
                var colorCode = string.IsNullOrWhiteSpace(hex) ? fallback : hex;
                return (Brush)new BrushConverter().ConvertFromString(colorCode)!;
            }
            catch
            {
                return (Brush)new BrushConverter().ConvertFromString(fallback)!;
            }
        }
    }
}
