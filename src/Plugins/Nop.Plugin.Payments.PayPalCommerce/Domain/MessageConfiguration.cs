using System.Text.Json.Serialization;

namespace Nop.Plugin.Payments.PayPalCommerce.Domain;

/// <summary>
/// Represents the Pay Later message configuration
/// </summary>
public class MessageConfiguration
{
    #region Properties

    /// <summary>
    /// Gets or sets the placement where the message is to be shown
    /// </summary>
    [JsonPropertyName("placement")]
    public string Placement { get; set; }

    /// <summary>
    /// Gets or sets the status, a value whether the placement is checked or not in the configurator
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; }

    /// <summary>
    /// Gets or sets the message layout
    /// </summary>
    [JsonPropertyName("layout")]
    public string Layout { get; set; }

    /// <summary>
    /// Gets or sets the logo type used in the message
    /// </summary>
    [JsonPropertyName("logo-type")]
    public string LogoType { get; set; }

    /// <summary>
    /// Gets or sets the position of the PayPal or PayPal Credit logo in the message
    /// </summary>
    [JsonPropertyName("logo-position")]
    public string LogoPosition { get; set; }

    /// <summary>
    /// Gets or sets the text and logo color of the message
    /// </summary>
    [JsonPropertyName("text-color")]
    public string TextColor { get; set; }

    /// <summary>
    /// Gets or sets the size of the message text
    /// </summary>
    [JsonPropertyName("text-size")]
    public string TextSize { get; set; }

    #endregion
}