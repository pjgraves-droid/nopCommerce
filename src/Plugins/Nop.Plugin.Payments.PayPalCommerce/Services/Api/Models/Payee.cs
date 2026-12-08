using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the merchant who receives the funds and fulfills the order. The merchant is also known as the payee.
/// </summary>
public class Payee
{
    #region Properties

    /// <summary>
    /// Gets or sets the email address of merchant.
    /// </summary>
    [JsonPropertyName("email_address")]
    public string EmailAddress { get; set; }

    /// <summary>
    /// Gets or sets the encrypted PayPal account ID of the merchant.
    /// </summary>
    [JsonPropertyName("merchant_id")]
    public string MerchantId { get; set; }

    #endregion
}