using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TemplateAttributes
{
    /// <summary>
    /// An object that specifies the custom attributes values to use for variables in the message template. This object contains different categories of key-value pairs. Each key defines a variable or placeholder in the message template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomAttributes")]
    public IReadOnlyDictionary<string, string>? CustomAttributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// An object that specifies the customer profile attributes values to use for variables in the message template. This object contains different categories of key-value pairs. Each key defines a variable or placeholder in the message template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerProfileAttributes")]
    public string? CustomerProfileAttributes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TemplateAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomAttributes.ValueEquals(other.CustomAttributes)
            && CustomerProfileAttributes.ValueEquals(other.CustomerProfileAttributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomAttributes);
        hash.AddValue(CustomerProfileAttributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
