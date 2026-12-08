using System.Text.Json.Serialization;

namespace Nop.Plugin.Widgets.FacebookPixel.Domain;

public class ConversionsEvent
{
    /// <summary>
    /// Gets or sets an array of server event objects
    /// </summary>
    [JsonPropertyName("data")]
    public List<ConversionsEventDatum> Data { get; set; }
}