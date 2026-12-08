using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Nop.Plugin.Shipping.UPS.API;

/// <summary>
/// Serializes null values of string properties marked with [Required(AllowEmptyStrings = true)] as empty strings
/// </summary>
public class NullToEmptyStringResolver : DefaultJsonTypeInfoResolver
{
    public override JsonTypeInfo GetTypeInfo(Type type, JsonSerializerOptions options)
    {
        var typeInfo = base.GetTypeInfo(type, options);
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
            return typeInfo;

        foreach (var property in typeInfo.Properties)
        {
            if (property.PropertyType != typeof(string) || property.Get is not { } getter)
                continue;

            var required = property.AttributeProvider?.GetCustomAttributes(typeof(RequiredAttribute), true)
                .OfType<RequiredAttribute>().FirstOrDefault();
            if (required?.AllowEmptyStrings != true)
                continue;

            property.Get = target => getter(target) ?? string.Empty;
        }

        return typeInfo;
    }
}
