using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PredefinedAttribute
{
    /// <summary>
    /// The name of the predefined attribute.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Values")]
    public PredefinedAttributeValues? Values { get; init; }

    /// <summary>
    /// Values that enable you to categorize your predefined attributes. You can use them in custom UI elements across the Connect Customer admin website.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Purposes")]
    public IReadOnlyList<string>? Purposes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AttributeConfiguration")]
    public PredefinedAttributeConfiguration? AttributeConfiguration { get; init; }

    /// <summary>
    /// Last modified time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// Last modified region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PredefinedAttribute? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Values.ValueEquals(other.Values)
            && Purposes.ValueEquals(other.Purposes)
            && AttributeConfiguration.ValueEquals(other.AttributeConfiguration)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Values);
        hash.AddValue(Purposes);
        hash.AddValue(AttributeConfiguration);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
