using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record PutProfileObjectTypeResponse
{
    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    [JsonPropertyName("ObjectTypeName")]
    public required string ObjectTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the profile object type.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the object template.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TemplateId")]
    public string? TemplateId { get; init; }

    /// <summary>
    /// The number of days until the data in the object expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDays")]
    public int? ExpirationDays { get; init; }

    /// <summary>
    /// The customer-provided key to encrypt the profile object that will be created in this profile object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EncryptionKey")]
    public string? EncryptionKey { get; init; }

    /// <summary>
    /// Indicates whether a profile should be created when data is received if one doesn’t exist for an object of this type. The default is FALSE. If the AllowProfileCreation flag is set to FALSE, then the service tries to fetch a standard profile and associate this object with the profile. If it is set to TRUE, and if no match is found, then the service creates a new standard profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowProfileCreation")]
    public bool? AllowProfileCreation { get; init; }

    /// <summary>
    /// The format of your sourceLastUpdatedTimestamp that was previously set up in fields that were parsed using SimpleDateFormat. If you have sourceLastUpdatedTimestamp in your field, you must set up sourceLastUpdatedTimestampFormat.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceLastUpdatedTimestampFormat")]
    public string? SourceLastUpdatedTimestampFormat { get; init; }

    /// <summary>
    /// The amount of profile object max count assigned to the object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxProfileObjectCount")]
    public int? MaxProfileObjectCount { get; init; }

    /// <summary>
    /// The amount of provisioned profile object max count available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxAvailableProfileObjectCount")]
    public int? MaxAvailableProfileObjectCount { get; init; }

    /// <summary>
    /// An integer that determines the priority of this object type when data from multiple sources is ingested. Lower values take priority. Object types without a specified source priority default to the lowest priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourcePriority")]
    public int? SourcePriority { get; init; }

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

    /// <summary>
    /// The timestamp of when the domain was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp of when the domain was most recently edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PutProfileObjectTypeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ObjectTypeName.ValueEquals(other.ObjectTypeName)
            && Description.ValueEquals(other.Description)
            && TemplateId.ValueEquals(other.TemplateId)
            && ExpirationDays.ValueEquals(other.ExpirationDays)
            && EncryptionKey.ValueEquals(other.EncryptionKey)
            && AllowProfileCreation.ValueEquals(other.AllowProfileCreation)
            && SourceLastUpdatedTimestampFormat.ValueEquals(other.SourceLastUpdatedTimestampFormat)
            && MaxProfileObjectCount.ValueEquals(other.MaxProfileObjectCount)
            && MaxAvailableProfileObjectCount.ValueEquals(other.MaxAvailableProfileObjectCount)
            && SourcePriority.ValueEquals(other.SourcePriority)
            && Fields.ValueEquals(other.Fields)
            && Keys.ValueEquals(other.Keys)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ObjectTypeName);
        hash.AddValue(Description);
        hash.AddValue(TemplateId);
        hash.AddValue(ExpirationDays);
        hash.AddValue(EncryptionKey);
        hash.AddValue(AllowProfileCreation);
        hash.AddValue(SourceLastUpdatedTimestampFormat);
        hash.AddValue(MaxProfileObjectCount);
        hash.AddValue(MaxAvailableProfileObjectCount);
        hash.AddValue(SourcePriority);
        hash.AddValue(Fields);
        hash.AddValue(Keys);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
