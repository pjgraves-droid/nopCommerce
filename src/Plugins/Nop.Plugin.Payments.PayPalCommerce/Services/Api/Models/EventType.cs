using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the event type
/// </summary>
public class EventType
{
    #region Properties

    /// <summary>
    /// Gets or sets the unique event name.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the human-readable description of the event.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; }

    /// <summary>
    /// Gets or sets the status of a webhook event.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; }

    /// <summary>
    /// Gets or sets the identifier for the event type example: 1.0/2.0 etc.
    /// </summary>
    [JsonPropertyName("resource_versions")]
    public List<string> ResourceVersions { get; set; }

    #endregion
}