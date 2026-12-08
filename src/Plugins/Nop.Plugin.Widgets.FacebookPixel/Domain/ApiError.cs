using System.Text.Json.Serialization;

namespace Nop.Plugin.Widgets.FacebookPixel.Domain;

/// <summary>
/// Represents API error
/// </summary>
public class ApiError
{
    /// <summary>
    /// Gets or sets a human-readable description of the error
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; }

    /// <summary>
    /// Gets or sets an error type
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; }

    /// <summary>
    /// Gets or sets an error code
    /// </summary>
    [JsonPropertyName("code")]
    public int? Code { get; set; }

    /// <summary>
    /// Gets or sets an additional information about the error
    /// </summary>
    [JsonPropertyName("error_subcode")]
    public int? Subcode { get; set; }

    /// <summary>
    /// Gets or sets the message to display to the user
    /// </summary>
    [JsonPropertyName("error_user_msg")]
    public string UserMessage { get; set; }

    /// <summary>
    /// Gets or sets the title of the dialog, if shown
    /// </summary>
    [JsonPropertyName("error_user_title")]
    public string UserTitle { get; set; }

    /// <summary>
    /// Gets or sets the internal support identifier
    /// </summary>
    [JsonPropertyName("fbtrace_id")]
    public string DebugId { get; set; }
}