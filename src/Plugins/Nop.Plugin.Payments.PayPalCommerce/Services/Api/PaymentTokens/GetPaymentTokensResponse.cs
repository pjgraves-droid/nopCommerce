using System.Text.Json.Serialization;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.PaymentTokens;

/// <summary>
/// Represents the response to a request to get customers' payment tokens
/// </summary>
public class GetPaymentTokensResponse : IApiResponse
{
    #region Properties

    /// <summary>
    /// Gets or sets the array of payment tokens.
    /// </summary>
    [JsonPropertyName("payment_tokens")]
    public List<PaymentToken> PaymentTokens { get; set; }

    /// <summary>
    /// Gets or sets the array of request-related [HATEOAS links](/docs/api/reference/api-responses/#hateoas-links). To complete payer approval, use the `approve` link with the `GET` method.
    /// </summary>
    [JsonPropertyName("links")]
    public List<Link> Links { get; set; }

    /// <summary>
    /// Gets or sets the customer in merchant's system of records.
    /// </summary>
    [JsonPropertyName("customer")]
    public Payer Customer { get; set; }

    /// <summary>
    /// Gets or sets the total number of items.
    /// </summary>
    [JsonPropertyName("total_items")]
    public int? TotalItems { get; set; }

    /// <summary>
    /// Gets or sets the total number of pages.
    /// </summary>
    [JsonPropertyName("total_pages")]
    public int? TotalPages { get; set; }

    #endregion

}