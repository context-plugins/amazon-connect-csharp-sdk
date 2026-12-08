using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record QueueModel
{
    /// <summary>
    /// The name of the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueArn")]
    public string? QueueArn { get; init; }

    /// <summary>
    /// The identifier for the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueueId")]
    public string? QueueId { get; init; }

    /// <summary>
    /// The description of the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundCallerConfig")]
    public OutboundCallerConfig? OutboundCallerConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutboundEmailConfig")]
    public OutboundEmailConfig? OutboundEmailConfig { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HoursOfOperationId")]
    public string? HoursOfOperationId { get; init; }

    /// <summary>
    /// The maximum number of contacts that can be in the queue before it is considered full.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxContacts")]
    public int? MaxContacts { get; init; }

    /// <summary>
    /// The status of the queue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusEnabled? Status { get; init; }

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

    /// <summary>
    /// The timestamp when this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where this resource was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QueueModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && QueueArn.ValueEquals(other.QueueArn)
            && QueueId.ValueEquals(other.QueueId)
            && Description.ValueEquals(other.Description)
            && OutboundCallerConfig.ValueEquals(other.OutboundCallerConfig)
            && OutboundEmailConfig.ValueEquals(other.OutboundEmailConfig)
            && HoursOfOperationId.ValueEquals(other.HoursOfOperationId)
            && MaxContacts.ValueEquals(other.MaxContacts)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(QueueArn);
        hash.AddValue(QueueId);
        hash.AddValue(Description);
        hash.AddValue(OutboundCallerConfig);
        hash.AddValue(OutboundEmailConfig);
        hash.AddValue(HoursOfOperationId);
        hash.AddValue(MaxContacts);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
