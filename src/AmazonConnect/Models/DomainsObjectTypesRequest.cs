using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsObjectTypesRequest
{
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
    /// A unique identifier for the object template. For some attributes in the request, the service will use the default value from the object template when TemplateId is present. If these attributes are present in the request, the service may return a BadRequestException. These attributes include: AllowProfileCreation, SourceLastUpdatedTimestampFormat, Fields, and Keys. For example, if AllowProfileCreation is set to true when TemplateId is set, the service may return a BadRequestException.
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
    /// The format of your sourceLastUpdatedTimestamp that was previously set up.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceLastUpdatedTimestampFormat")]
    public string? SourceLastUpdatedTimestampFormat { get; init; }

    /// <summary>
    /// The amount of profile object max count assigned to the object type
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxProfileObjectCount")]
    public int? MaxProfileObjectCount { get; init; }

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

    public virtual bool Equals(DomainsObjectTypesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Description.ValueEquals(other.Description)
            && TemplateId.ValueEquals(other.TemplateId)
            && ExpirationDays.ValueEquals(other.ExpirationDays)
            && EncryptionKey.ValueEquals(other.EncryptionKey)
            && AllowProfileCreation.ValueEquals(other.AllowProfileCreation)
            && SourceLastUpdatedTimestampFormat.ValueEquals(other.SourceLastUpdatedTimestampFormat)
            && MaxProfileObjectCount.ValueEquals(other.MaxProfileObjectCount)
            && SourcePriority.ValueEquals(other.SourcePriority)
            && Fields.ValueEquals(other.Fields)
            && Keys.ValueEquals(other.Keys)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Description);
        hash.AddValue(TemplateId);
        hash.AddValue(ExpirationDays);
        hash.AddValue(EncryptionKey);
        hash.AddValue(AllowProfileCreation);
        hash.AddValue(SourceLastUpdatedTimestampFormat);
        hash.AddValue(MaxProfileObjectCount);
        hash.AddValue(SourcePriority);
        hash.AddValue(Fields);
        hash.AddValue(Keys);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
