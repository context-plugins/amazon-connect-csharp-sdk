using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetProfileObjectTypeTemplateResponse
{
    /// <summary>
    /// A unique identifier for the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateId")]
    public string? TemplateId { get; init; }

    /// <summary>
    /// The name of the source of the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceName")]
    public string? SourceName { get; init; }

    /// <summary>
    /// The source of the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceObject")]
    public string? SourceObject { get; init; }

    /// <summary>
    /// The default maximum number of objects of this object type that can be stored per profile. This default applies when you don't set MaxProfileObjectCount on an object type created from this template. If this value isn't present, no default limit applies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultMaxProfileObjectCount")]
    public int? DefaultMaxProfileObjectCount { get; init; }

    /// <summary>
    /// The timestamp after which DefaultMaxProfileObjectCount takes effect. The default limit applies only to domains created after this time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultMaxProfileObjectCountEffectiveAfter")]
    public DateTimeOffset? DefaultMaxProfileObjectCountEffectiveAfter { get; init; }

    /// <summary>
    /// Indicates whether the template is store-only. Objects of an object type created from a store-only template are ingested and stored, but the object type can't be used by calculated attributes or event triggers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StoreOnly")]
    public bool? StoreOnly { get; init; }

    /// <summary>
    /// Indicates whether a profile should be created when data is received if one doesn’t exist for an object of this type. The default is FALSE. If the AllowProfileCreation flag is set to FALSE, then the service tries to fetch a standard profile and associate this object with the profile. If it is set to TRUE, and if no match is found, then the service creates a new standard profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowProfileCreation")]
    public bool? AllowProfileCreation { get; init; }

    /// <summary>
    /// The format of your sourceLastUpdatedTimestamp that was previously set up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceLastUpdatedTimestampFormat")]
    public string? SourceLastUpdatedTimestampFormat { get; init; }

    /// <summary>
    /// A map of the name and ObjectType field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Fields")]
    public IReadOnlyDictionary<string, ObjectTypeField>? Fields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// A list of unique keys that can be used to map data to the profile.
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

    public virtual bool Equals(GetProfileObjectTypeTemplateResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TemplateId.ValueEquals(other.TemplateId)
            && SourceName.ValueEquals(other.SourceName)
            && SourceObject.ValueEquals(other.SourceObject)
            && DefaultMaxProfileObjectCount.ValueEquals(other.DefaultMaxProfileObjectCount)
            && DefaultMaxProfileObjectCountEffectiveAfter.ValueEquals(other.DefaultMaxProfileObjectCountEffectiveAfter)
            && StoreOnly.ValueEquals(other.StoreOnly)
            && AllowProfileCreation.ValueEquals(other.AllowProfileCreation)
            && SourceLastUpdatedTimestampFormat.ValueEquals(other.SourceLastUpdatedTimestampFormat)
            && Fields.ValueEquals(other.Fields)
            && Keys.ValueEquals(other.Keys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TemplateId);
        hash.AddValue(SourceName);
        hash.AddValue(SourceObject);
        hash.AddValue(DefaultMaxProfileObjectCount);
        hash.AddValue(DefaultMaxProfileObjectCountEffectiveAfter);
        hash.AddValue(StoreOnly);
        hash.AddValue(AllowProfileCreation);
        hash.AddValue(SourceLastUpdatedTimestampFormat);
        hash.AddValue(Fields);
        hash.AddValue(Keys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
