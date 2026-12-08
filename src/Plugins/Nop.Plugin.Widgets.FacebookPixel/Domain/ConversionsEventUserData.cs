using System.Text.Json.Serialization;

namespace Nop.Plugin.Widgets.FacebookPixel.Domain;

public class ConversionsEventUserData
{
    /// <summary>
    /// Gets or sets the customer identifier
    /// </summary>
    [JsonIgnore]
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the client ip address
    /// </summary>
    [JsonPropertyName("client_ip_address")]
    public string ClientIpAddress { get; set; }

    /// <summary>
    /// Gets or sets the client user agent
    /// </summary>
    [JsonPropertyName("client_user_agent")]
    public string ClientUserAgent { get; set; }

    /// <summary>
    /// Gets or sets the hashed email address
    /// </summary>
    [JsonPropertyName("em")]
    public List<string> EmailAddress { get; set; }

    /// <summary>
    /// Gets or sets the hashed phone number
    /// </summary>
    [JsonPropertyName("ph")]
    public List<string> PhoneNumber { get; set; }

    /// <summary>
    /// Gets or sets the hashed first name
    /// </summary>
    [JsonPropertyName("fn")]
    public List<string> FirstName { get; set; }

    /// <summary>
    /// Gets or sets the hashed last name
    /// </summary>
    [JsonPropertyName("ln")]
    public List<string> LastName { get; set; }

    /// <summary>
    /// Gets or sets the hashed date of birth
    /// </summary>
    [JsonPropertyName("db")]
    public List<string> DateOfBirth { get; set; }

    /// <summary>
    /// Gets or sets the hashed gender
    /// </summary>
    [JsonPropertyName("ge")]
    public List<string> Gender { get; set; }

    /// <summary>
    /// Gets or sets the hashed city
    /// </summary>
    [JsonPropertyName("ct")]
    public List<string> City { get; set; }

    /// <summary>
    /// Gets or sets the hashed state
    /// </summary>
    [JsonPropertyName("st")]
    public List<string> State { get; set; }

    /// <summary>
    /// Gets or sets the hashed zip code
    /// </summary>
    [JsonPropertyName("zp")]
    public List<string> Zip { get; set; }

    /// <summary>
    /// Gets or sets the hashed country
    /// </summary>
    [JsonPropertyName("country")]
    public List<string> Country { get; set; }

    /// <summary>
    /// Gets or sets the hashed external id
    /// </summary>
    [JsonPropertyName("external_id")]
    public List<string> ExternalId { get; set; }
}