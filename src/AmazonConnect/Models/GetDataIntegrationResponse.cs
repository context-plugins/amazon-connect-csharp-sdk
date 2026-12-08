using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetDataIntegrationResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// A unique identifier.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The KMS key ARN for the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The KMS key ARN for the DataIntegration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("KmsKey")]
    public string? KmsKey { get; init; }

    /// <summary>
    /// The URI of the data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceURI")]
    public string? SourceUri { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScheduleConfiguration")]
    public AppIntegrationsScheduleConfiguration? ScheduleConfiguration { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FileConfiguration")]
    public FileConfiguration? FileConfiguration { get; init; }

    /// <summary>
    /// The configuration for what data should be pulled from the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectConfiguration")]
    public IReadOnlyDictionary<string, JsonElement>? ObjectConfiguration
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetDataIntegrationResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && KmsKey.ValueEquals(other.KmsKey)
            && SourceUri.ValueEquals(other.SourceUri)
            && ScheduleConfiguration.ValueEquals(other.ScheduleConfiguration)
            && Tags.ValueEquals(other.Tags)
            && FileConfiguration.ValueEquals(other.FileConfiguration)
            && ObjectConfiguration.ValueEquals(other.ObjectConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(KmsKey);
        hash.AddValue(SourceUri);
        hash.AddValue(ScheduleConfiguration);
        hash.AddValue(Tags);
        hash.AddValue(FileConfiguration);
        hash.AddValue(ObjectConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
