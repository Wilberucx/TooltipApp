using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Windows.Media;

namespace TooltipApp.Models
{
    public class LazyUiContent
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("status")]
        public string Status { get; set; } = "clean"; // "clean", "working", "error"

        [JsonPropertyName("stats")]
        public LazyStats Stats { get; set; } = new();

        [JsonPropertyName("sections")]
        public List<LazySection> Sections { get; set; } = new();

        [JsonPropertyName("actions")]
        public List<LazyAction> Actions { get; set; } = new();

        [JsonPropertyName("logs")]
        public List<LazyLog> Logs { get; set; } = new();

        [JsonPropertyName("theme")]
        public Dictionary<string, string> Theme { get; set; } = new();

        [JsonPropertyName("settings")]
        public LazySettings Settings { get; set; } = new();
    }

    public class LazySettings
    {
        [JsonPropertyName("density")]
        public string Density { get; set; } = "normal"; // compact, normal, relaxed

        [JsonPropertyName("font_size")]
        public double FontSize { get; set; } = 12;
    }

    public class LazyStats
    {
        [JsonPropertyName("loaded")]
        public int Loaded { get; set; }

        [JsonPropertyName("total")]
        public int Total { get; set; }

        [JsonPropertyName("time")]
        public string Time { get; set; } = "";
    }

    public class LazySection
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = "";

        [JsonPropertyName("items")]
        public List<LazyItem> Items { get; set; } = new();
    }

    public class LazyItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("status")]
        public string Status { get; set; } = "loaded"; // "loaded", "disabled", "error", "pending"

        [JsonPropertyName("message")]
        public string Message { get; set; } = "";

        [JsonPropertyName("details")]
        public string Details { get; set; } = "";

        [JsonIgnore]
        public Brush StatusColor { get; set; } = Brushes.Gray;
    }

    public class LazyAction
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = "";

        [JsonPropertyName("label")]
        public string Label { get; set; } = "";
    }

    public class LazyLog
    {
        [JsonPropertyName("time")]
        public string Time { get; set; } = "";

        [JsonPropertyName("level")]
        public string Level { get; set; } = "info"; // "info", "error", "success", "warning"

        [JsonPropertyName("message")]
        public string Message { get; set; } = "";

        [JsonIgnore]
        public string FullLog => $"[{Time}] {Message}";

        [JsonIgnore]
        public Brush LevelColor { get; set; } = Brushes.White;
    }
}
