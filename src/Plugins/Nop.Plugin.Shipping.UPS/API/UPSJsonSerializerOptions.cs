using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Nop.Plugin.Shipping.UPS.API;

/// <summary>
/// Configures System.Text.Json options for the UPS API clients
/// </summary>
public static class UPSJsonSerializerOptions
{
    public static void Configure(JsonSerializerOptions options, bool nullToEmptyStrings = true)
    {
        if (nullToEmptyStrings)
            options.TypeInfoResolver = new NullToEmptyStringResolver();
        options.PropertyNameCaseInsensitive = true;
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
        options.Converters.Add(new LenientStringJsonConverter());
    }
}
