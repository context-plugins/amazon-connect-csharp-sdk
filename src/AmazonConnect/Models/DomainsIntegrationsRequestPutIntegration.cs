using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainsIntegrationsRequestPutIntegration
{
    /// <summary>
    /// The URI of the S3 bucket or any other type of data source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Uri")]
    public string? Uri { get; init; }

    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectTypeName")]
    public string? ObjectTypeName { get; init; }

    /// <summary>
    /// A map in which each key is an event type from an external application such as Segment or Shopify, and each value is an ObjectTypeName (template) used to ingest the event. It supports the following event types: SegmentIdentify, ShopifyCreateCustomers, ShopifyUpdateCustomers, ShopifyCreateDraftOrders, ShopifyUpdateDraftOrders, ShopifyCreateOrders, and ShopifyUpdatedOrders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectTypeNames")]
    public IReadOnlyDictionary<string, string>? ObjectTypeNames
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

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowDefinition")]
    public FlowDefinition? FlowDefinition { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role. The Integration uses this role to make Customer Profiles requests on your behalf.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// A list of unique names for active event triggers associated with the integration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventTriggerNames")]
    public IReadOnlyList<string>? EventTriggerNames { get; init; }

    /// <summary>
    /// Specifies whether the integration applies to profile level data (associated with profiles) or domain level data (not associated with any specific profile). The default value is PROFILE.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Scope")]
    public ScopeAmazonConnectServiceIntegrationsApi? Scope { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsIntegrationsRequestPutIntegration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Uri.ValueEquals(other.Uri)
            && ObjectTypeName.ValueEquals(other.ObjectTypeName)
            && ObjectTypeNames.ValueEquals(other.ObjectTypeNames)
            && Tags.ValueEquals(other.Tags)
            && FlowDefinition.ValueEquals(other.FlowDefinition)
            && RoleArn.ValueEquals(other.RoleArn)
            && EventTriggerNames.ValueEquals(other.EventTriggerNames)
            && Scope.ValueEquals(other.Scope)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Uri);
        hash.AddValue(ObjectTypeName);
        hash.AddValue(ObjectTypeNames);
        hash.AddValue(Tags);
        hash.AddValue(FlowDefinition);
        hash.AddValue(RoleArn);
        hash.AddValue(EventTriggerNames);
        hash.AddValue(Scope);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
