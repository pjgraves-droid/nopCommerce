﻿using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api;

namespace Nop.Plugin.Payments.PayPalCommerce.Services;

/// <summary>
/// Represents JSON serialization helpers for PayPal API objects
/// </summary>
public static class PayPalCommerceJsonSerializer
{
    #region Properties

    /// <summary>
    /// Gets the default serializer options
    /// </summary>
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new LenientStringJsonConverter() }
    };

    /// <summary>
    /// Gets the serializer options that skip null values
    /// </summary>
    public static JsonSerializerOptions IgnoreNullOptions { get; } = new(Options)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>
    /// Gets the serializer options to write indented JSON
    /// </summary>
    public static JsonSerializerOptions IndentedOptions { get; } = new(Options)
    {
        WriteIndented = true
    };

    #endregion

    #region Methods

    /// <summary>
    /// Serialize the object (using its runtime type) to JSON
    /// </summary>
    /// <param name="value">Object to serialize</param>
    /// <param name="options">Serializer options; pass null to use default ones</param>
    /// <returns>JSON string</returns>
    public static string Serialize(object value, JsonSerializerOptions options = null)
    {
        return value is null ? "null" : JsonSerializer.Serialize(value, value.GetType(), options ?? Options);
    }

    /// <summary>
    /// Deserialize JSON to the object
    /// </summary>
    /// <typeparam name="T">Object type</typeparam>
    /// <param name="json">JSON string</param>
    /// <returns>Object; default value if JSON is empty</returns>
    public static T Deserialize<T>(string json)
    {
        return string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, Options);
    }

    /// <summary>
    /// Deserialize JSON to the anonymous type
    /// </summary>
    /// <typeparam name="T">Anonymous type</typeparam>
    /// <param name="json">JSON string</param>
    /// <param name="template">Anonymous type object</param>
    /// <returns>Object; default value if JSON is empty</returns>
    public static T DeserializeAnonymousType<T>(string json, T template)
    {
        return Deserialize<T>(json);
    }

    /// <summary>
    /// Format JSON string as indented
    /// </summary>
    /// <param name="json">JSON string</param>
    /// <returns>Indented JSON string</returns>
    public static string FormatIndented(string json)
    {
        return JsonNode.Parse(json)?.ToJsonString(IndentedOptions) ?? string.Empty;
    }

    #endregion
}
