using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

/// <summary>
/// Represents the phone details
/// </summary>
public class Phone
{
    #region Properties

    /// <summary>
    /// Gets or sets the phone type.
    /// </summary>
    [JsonPropertyName("phone_type")]
    public string PhoneType { get; set; }

    /// <summary>
    /// Gets or sets the phone number, in its canonical international [E.164 numbering plan format](https://www.itu.int/rec/T-REC-E.164/en).
    /// </summary>
    [JsonPropertyName("phone_number")]
    public PhoneNumber PhoneNumber { get; set; }

    #endregion
}