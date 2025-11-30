using System.Text.Json;
using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// JSON converter for LayoutMode enum that handles case-insensitive values
/// </summary>
public class LayoutModeConverter : JsonConverter<LayoutMode>
{
    public override LayoutMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return LayoutMode.List; // Default

        // Convert to PascalCase for matching
        var pascalCase = char.ToUpper(value[0]) + value.Substring(1).ToLower();

        return pascalCase switch
        {
            "Grid" => LayoutMode.Grid,
            "List" => LayoutMode.List,
            _ => LayoutMode.List // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, LayoutMode value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }
}
