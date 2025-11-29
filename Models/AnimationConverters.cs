using System.Text.Json;
using System.Text.Json.Serialization;

namespace TooltipApp.Models;

/// <summary>
/// JSON converter for AnimationType enum that handles snake_case
/// </summary>
public class AnimationTypeConverter : JsonConverter<AnimationType>
{
    public override AnimationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return AnimationType.Fade; // Default

        // Convert snake_case to PascalCase
        var pascalCase = ConvertToPascalCase(value);

        return pascalCase switch
        {
            "None" => AnimationType.None,
            "Fade" => AnimationType.Fade,
            "SlideLeft" => AnimationType.SlideLeft,
            "SlideRight" => AnimationType.SlideRight,
            "SlideUp" => AnimationType.SlideUp,
            "SlideDown" => AnimationType.SlideDown,
            _ => AnimationType.Fade // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, AnimationType value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static string ConvertToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;

        var parts = snakeCase.Split('_');
        var result = string.Join("", parts.Select(p => 
            p.Length > 0 ? char.ToUpper(p[0]) + p.Substring(1).ToLower() : p));
        
        return result;
    }
}

/// <summary>
/// JSON converter for EasingFunction enum that handles snake_case
/// </summary>
public class EasingFunctionConverter : JsonConverter<EasingFunction>
{
    public override EasingFunction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetString();
        if (string.IsNullOrEmpty(value))
            return EasingFunction.EaseOut; // Default

        // Convert snake_case to PascalCase
        var pascalCase = ConvertToPascalCase(value);

        return pascalCase switch
        {
            "Linear" => EasingFunction.Linear,
            "EaseIn" => EasingFunction.EaseIn,
            "EaseOut" => EasingFunction.EaseOut,
            "EaseInOut" => EasingFunction.EaseInOut,
            "Bounce" => EasingFunction.Bounce,
            _ => EasingFunction.EaseOut // Default fallback
        };
    }

    public override void Write(Utf8JsonWriter writer, EasingFunction value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString());
    }

    private static string ConvertToPascalCase(string snakeCase)
    {
        if (string.IsNullOrEmpty(snakeCase))
            return snakeCase;

        var parts = snakeCase.Split('_');
        var result = string.Join("", parts.Select(p => 
            p.Length > 0 ? char.ToUpper(p[0]) + p.Substring(1).ToLower() : p));
        
        return result;
    }
}
