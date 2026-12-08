using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DetectedProfileObjectType
{
    /// <summary>
    /// The format of sourceLastUpdatedTimestamp that was detected in fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceLastUpdatedTimestampFormat")]
    public string? SourceLastUpdatedTimestampFormat { get; init; }

    /// <summary>
    /// A map of the name and the ObjectType field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fields")]
    public IReadOnlyDictionary<string, ObjectTypeField>? Fields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of unique keys that can be used to map data to a profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Keys")]
    public IReadOnlyDictionary<string, JsonElement>? Keys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetectedProfileObjectType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceLastUpdatedTimestampFormat.ValueEquals(other.SourceLastUpdatedTimestampFormat)
            && Fields.ValueEquals(other.Fields)
            && Keys.ValueEquals(other.Keys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceLastUpdatedTimestampFormat);
        hash.AddValue(Fields);
        hash.AddValue(Keys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
