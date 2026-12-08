﻿using System.Text.Json;
using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api;

/// <summary>
/// Reads JSON numbers and booleans into string properties (as Newtonsoft.Json did)
/// </summary>
public class LenientStringJsonConverter : JsonConverter<string>
{
    public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => reader.GetString(),
            JsonTokenType.Number => JsonDocument.ParseValue(ref reader).RootElement.GetRawText(),
            JsonTokenType.True => bool.TrueString,
            JsonTokenType.False => bool.FalseString,
            _ => throw new JsonException($"Unexpected token {reader.TokenType} when parsing a string")
        };
    }

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value);
    }
}
