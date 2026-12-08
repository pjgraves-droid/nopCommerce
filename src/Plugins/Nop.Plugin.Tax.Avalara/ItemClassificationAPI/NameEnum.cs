using System.Text.Json.Serialization;
using System.Runtime.Serialization;

namespace Nop.Plugin.Tax.Avalara.ItemClassificationAPI;

public enum NameEnum
{
    [EnumMember(Value = "coo")]
    [JsonStringEnumMemberName("coo")]
    Coo,

    [EnumMember(Value = "description")]
    [JsonStringEnumMemberName("description")]
    Description,

    [EnumMember(Value = "image_url")]
    [JsonStringEnumMemberName("image_url")]
    ImageUrl,

    [EnumMember(Value = "url")]
    [JsonStringEnumMemberName("url")]
    Url,

    [EnumMember(Value = "material")]
    [JsonStringEnumMemberName("material")]
    Material,

    [EnumMember(Value = "price")]
    [JsonStringEnumMemberName("price")]
    Price,

    [EnumMember(Value = "weight")]
    [JsonStringEnumMemberName("weight")]
    Weight,

    [EnumMember(Value = "height")]
    [JsonStringEnumMemberName("height")]
    Height,

    [EnumMember(Value = "length")]
    [JsonStringEnumMemberName("length")]
    Length,

    [EnumMember(Value = "width")]
    [JsonStringEnumMemberName("width")]
    Width,
}