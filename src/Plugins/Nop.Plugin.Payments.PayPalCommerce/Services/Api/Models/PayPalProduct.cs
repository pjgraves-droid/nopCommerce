using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the PayPal product details object
/// </summary>
public class PayPalProduct
{
    #region Properties

    /// <summary>
    /// Gets or sets the name of the product.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the vetting status of the product, if applicable.
    /// </summary>
    [JsonPropertyName("vetting_status")]
    public string VettingStatus { get; set; }

    /// <summary>
    /// Gets or sets the status of the product.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; }

    /// <summary>
    /// Gets or sets the array of the capability names bundled in the parent product.
    /// </summary>
    [JsonPropertyName("capabilities")]
    public List<string> Capabilities { get; set; }

    #endregion
}