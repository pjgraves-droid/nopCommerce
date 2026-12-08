using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the merchant onboarding details
/// </summary>
public class Onboarding
{
    #region Properties

    /// <summary>
    /// Gets or sets the partner PayPal ID or Merchant ID.
    /// </summary>
    [JsonPropertyName("partnerId")]
    public string Id { get; set; }

    /// <summary>
    /// Gets or sets the main PayPal product to which the partner wants to onboard the customer.
    /// </summary>
    [JsonPropertyName("product")]
    public string Product { get; set; }

    /// <summary>
    /// Gets or sets the array of PayPal products to which the partner wants to onboard the customer.
    /// </summary>
    [JsonPropertyName("secondaryProducts")]
    public string SecondaryProducts { get; set; }

    /// <summary>
    /// Gets or sets the array of capabilities.
    /// </summary>
    [JsonPropertyName("capabilities")]
    public string Capabilities { get; set; }

    /// <summary>
    /// Gets or sets the array of features that partner can access, or use, in PayPal on behalf of the seller. The seller grants permission for these features to the partner.
    /// </summary>
    [JsonPropertyName("features")]
    public string Features { get; set; }

    /// <summary>
    /// Gets or sets the integration type.
    /// </summary>
    [JsonPropertyName("integrationType")]
    public string IntegrationType { get; set; }

    /// <summary>
    /// Gets or sets the partner Client ID.
    /// </summary>
    [JsonPropertyName("partnerClientId")]
    public string ClientId { get; set; }

    /// <summary>
    /// Gets or sets the URL to which to redirect the customer upon completion of the onboarding process.
    /// </summary>
    [JsonPropertyName("returnToPartnerUrl")]
    public string ReturnToUrl { get; set; }

    /// <summary>
    /// Gets or sets the partner logo URL to display in the customer's onboarding flow.
    /// </summary>
    [JsonPropertyName("partnerLogoUrl")]
    public string LogoUrl { get; set; }

    /// <summary>
    /// Gets or sets the display mode.
    /// </summary>
    [JsonPropertyName("displayMode")]
    public string DisplayMode { get; set; }

    /// <summary>
    /// Gets or sets the random number (more than 40 chars) to be generated per invocation.
    /// </summary>
    [JsonPropertyName("sellerNonce")]
    public string SellerNonce { get; set; }

    #endregion
}