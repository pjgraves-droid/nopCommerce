using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the patch object to apply partial updates to resources
/// </summary>
public class Patch<TValue> where TValue : class
{
    #region Properties

    /// <summary>
    /// Gets or sets the operation.
    /// </summary>
    [JsonPropertyName("op")]
    public string Op { get; set; }

    /// <summary>
    /// Gets or sets the [JSON Pointer](https://tools.ietf.org/html/rfc6901) to the target document location at which to complete the operation.
    /// </summary>
    [JsonPropertyName("path")]
    public string Path { get; set; }

    /// <summary>
    /// Gets or sets the value to apply. The `remove`, `copy`, and `move` operations do not require a value.
    /// </summary>
    [JsonPropertyName("value")]
    public TValue Value { get; set; }

    /// <summary>
    /// Gets or sets the [JSON Pointer](https://tools.ietf.org/html/rfc6901) to the target document location from which to `move` the value.
    /// </summary>
    [JsonPropertyName("from")]
    public string From { get; set; }

    #endregion
}