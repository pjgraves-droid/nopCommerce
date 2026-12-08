using System.Text.Json.Serialization;
using Nop.Plugin.Payments.PayPalCommerce.Services.Api.Models;

namespace Nop.Plugin.Payments.PayPalCommerce.Services.Api;

/// <summary>
/// Represents the error response
/// </summary>
public class ErrorResponse : IApiResponse
{
    #region Properties

    /// <summary>
    /// Gets or sets the name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; }

    /// <summary>
    /// Gets or sets the message
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; }

    /// <summary>
    /// Gets or sets the debug id
    /// </summary>
    [JsonPropertyName("debug_id")]
    public string DebugId { get; set; }

    /// <summary>
    /// Gets or sets the details
    /// </summary>
    [JsonPropertyName("details")]
    public List<ErrorDetail> Details { get; set; }

    /// <summary>
    /// Gets or sets the links
    /// </summary>
    [JsonPropertyName("links")]
    public List<Link> Links { get; set; }

    #endregion

    #region Nested classes

    /// <summary>
    /// Represents the error detail
    /// </summary>
    public class ErrorDetail
    {
        /// <summary>
        /// Gets or sets the field
        /// </summary>
        [JsonPropertyName("field")]
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the value
        /// </summary>
        [JsonPropertyName("value")]
        public string Value { get; set; }

        /// <summary>
        /// Gets or sets the location
        /// </summary>
        [JsonPropertyName("location")]
        public string Location { get; set; }

        /// <summary>
        /// Gets or sets the issue
        /// </summary>
        [JsonPropertyName("issue")]
        public string Issue { get; set; }

        /// <summary>
        /// Gets or sets the description
        /// </summary>
        [JsonPropertyName("description")]
        public string Description { get; set; }
    }

    #endregion
}