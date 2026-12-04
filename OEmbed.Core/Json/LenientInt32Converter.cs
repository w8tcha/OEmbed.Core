namespace OEmbed.Core.Json;

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

/// <summary>
/// Reads an integer value that providers also send as a string (<c>"480"</c>),
/// a decimal number (<c>480.0</c>) or <c>null</c> (read as 0).
/// </summary>
internal sealed class LenientInt32Converter : JsonConverter<int>
{
    /// <inheritdoc />
    public override bool HandleNull => true;

    /// <inheritdoc />
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        switch (reader.TokenType)
        {
            case JsonTokenType.Null:
                return 0;
            case JsonTokenType.Number:
                return reader.TryGetInt32(out var number) ? number : ToInt32(reader.GetDouble());
            case JsonTokenType.String:
                var text = reader.GetString();

                if (string.IsNullOrWhiteSpace(text))
                {
                    return 0;
                }

                if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed))
                {
                    return parsed;
                }

                if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedDouble))
                {
                    return ToInt32(parsedDouble);
                }

                throw new JsonException($"'{text}' is not a number.");
            default:
                throw new JsonException($"Unexpected token {reader.TokenType} for a number value.");
        }
    }

    /// <inheritdoc />
    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value);
    }

    private static int ToInt32(double value)
    {
        if (double.IsNaN(value) || value < int.MinValue || value > int.MaxValue)
        {
            throw new JsonException($"{value} is out of range for a number value.");
        }

        return Convert.ToInt32(value, CultureInfo.InvariantCulture);
    }
}
