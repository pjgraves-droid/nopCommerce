using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the REST API application credentials
/// </summary>
public class Credentials
{
    #region Properties

    /// <summary>
    /// Gets or sets the REST API client id.
    /// </summary>
    [JsonPropertyName("client_id")]
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the REST API client secret.
    /// </summary>
    [JsonPropertyName("client_secret")]
    public string ClientSecret { get; set; }

    /// <summary>
    /// Gets or sets the PayPal-assigned ID for the payer.
    /// </summary>
    [JsonPropertyName("payer_id")]
    public string PayerId { get; set; }

    #endregion
}