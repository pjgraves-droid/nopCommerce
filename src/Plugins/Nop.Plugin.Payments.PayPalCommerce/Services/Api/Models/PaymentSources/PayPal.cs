using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models.PaymentSources;

/// <summary>
/// Represents the PayPal Wallet to use to fund a payment
/// </summary>
public class PayPal : Payer
{
    #region Properties

    /// <summary>
    /// Gets or sets the account identifier for a PayPal account.
    /// </summary>
    [JsonPropertyName("account_id")]
    public string AccountId { get; set; }

    /// <summary>
    /// Gets or sets the payer experience during the approval process for payment with PayPal.
    /// </summary>
    [JsonPropertyName("experience_context")]
    public ExperienceContext ExperienceContext { get; set; }

    /// <summary>
    /// Gets or sets the PayPal billing agreement ID. References an approved recurring payment for goods or services.
    /// </summary>
    [JsonPropertyName("billing_agreement_id")]
    public string BillingAgreementId { get; set; }

    /// <summary>
    /// Gets or sets the PayPal-generated ID for the saved card payment source. Typically stored on the merchant's server.
    /// </summary>
    [JsonPropertyName("vault_id")]
    public string VaultId { get; set; }

    /// <summary>
    /// Gets or sets the additional attributes associated with the use of this wallet.
    /// </summary>
    [JsonPropertyName("attributes")]
    public Attributes Attributes { get; set; }

    #endregion
}