using System.Text.Json.Serialization;

namespace Nop.Plugin.Tax.Avalara.ItemClassificationAPI;

public class ClassificationParameters
{
    /// <summary>
    /// The system has predefined list of parameter names that are known and processed accordingly
    /// </summary>
    /// <remarks>
    /// Required
    /// </remarks>
    [JsonPropertyName("name")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public NameEnum Name { get; set; }

    /// <summary>
    /// The parameter’s value
    /// </summary>
    /// <remarks>
    /// Required
    /// </remarks>
    [JsonPropertyName("value")]
    public string Value { get; set; }

    /// <summary>
    /// The unit of measurement code for the parameter. For price parameter the unit is required and must be currency code alpha ISO 4217. The only currency currently supported is “USD”
    /// </summary>
    [JsonPropertyName("unit")]
    public string Unit { get; set; }
}