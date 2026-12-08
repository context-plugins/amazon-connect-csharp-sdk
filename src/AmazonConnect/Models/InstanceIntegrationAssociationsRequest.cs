using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record InstanceIntegrationAssociationsRequest
{
    /// <summary>
    /// The type of information to be ingested.
    /// </summary>
    [JsonPropertyName("IntegrationType")]
    public required IntegrationTypeInstanceIntegrationAssociationsRequest IntegrationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the integration. When integrating with Amazon Web Services End User Messaging, the Connect Customer and Amazon Web Services End User Messaging instances must be in the same account.
    /// </summary>
    [JsonPropertyName("IntegrationArn")]
    public required string IntegrationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL for the external application. This field is only required for the EVENT integration type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationUrl")]
    public string? SourceApplicationUrl { get; init; }

    /// <summary>
    /// The name of the external application. This field is only required for the EVENT integration type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceApplicationName")]
    public string? SourceApplicationName { get; init; }

    /// <summary>
    /// The type of the data source. This field is only required for the EVENT integration type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceType")]
    public SourceTypeInstanceIntegrationAssociationsRequest? SourceType { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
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

    public virtual bool Equals(InstanceIntegrationAssociationsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IntegrationType.ValueEquals(other.IntegrationType)
            && IntegrationArn.ValueEquals(other.IntegrationArn)
            && SourceApplicationUrl.ValueEquals(other.SourceApplicationUrl)
            && SourceApplicationName.ValueEquals(other.SourceApplicationName)
            && SourceType.ValueEquals(other.SourceType)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IntegrationType);
        hash.AddValue(IntegrationArn);
        hash.AddValue(SourceApplicationUrl);
        hash.AddValue(SourceApplicationName);
        hash.AddValue(SourceType);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
