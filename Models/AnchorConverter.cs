using System.Text.Json;
using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// JSON converter for Anchor enum that handles both PascalCase and snake_case
/// </summary>
public class AnchorConverter : JsonConverter<Anchor>
{
    public override Anchor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return Anchor.BottomRight; // Default

        // Convert snake_case to PascalCase
        var pascalCase = ConvertToPascalCase(value);

        return pascalCase switch
        {
            "TopLeft" => Anchor.TopLeft,
            "TopCenter" => Anchor.TopCenter,
            "TopRight" => Anchor.TopRight,
            "CenterLeft" => Anchor.CenterLeft,
            "Center" => Anchor.Center,
            "CenterRight" => Anchor.CenterRight,
            "BottomLeft" => Anchor.BottomLeft,
            "BottomCenter" => Anchor.BottomCenter,
            "BottomRight" => Anchor.BottomRight,
            _ => Anchor.BottomRight // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, Anchor value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static string ConvertToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;

        // Split by underscore and capitalize each word
        var parts = snakeCase.Split('_');
        var result = string.Join("", parts.Select(p => 
            p.Length > 0 ? char.ToUpper(p[0]) + p.Substring(1).ToLower() : p));
        
        return result;
    }
}
