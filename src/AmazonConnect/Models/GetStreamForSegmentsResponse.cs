using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record GetStreamForSegmentsResponse
{
    /// <summary>
    /// The timestamp of when the stream was associated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedAt")]
    public DateTimeOffset? AssociatedAt { get; init; }

    /// <summary>
    /// A list of segments currently associated with the stream and their subscription status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssociatedSegments")]
    public IReadOnlyList<AssociatedSegment>? AssociatedSegments { get; init; }

    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainName")]
    public string? DomainName { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Amazon Kinesis data stream receiving segment membership events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationArn")]
    public string? DestinationArn { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the IAM role used for Amazon Kinesis and AWS Key Management Service (KMS) operations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationRoleArn")]
    public string? DestinationRoleArn { get; init; }

    /// <summary>
    /// The operational state of the destination stream. The following are valid values: RUNNING: The stream is associated and healthy. Segment membership events are being published. UNHEALTHY: The stream is associated but events cannot currently be published. See FailureReason for details. STOPPED: The stream is no longer publishing segment membership events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonConnectServiceSegmentStreamsApi? State { get; init; }

    /// <summary>
    /// The timestamp of when the stream was disassociated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DisassociatedAt")]
    public DateTimeOffset? DisassociatedAt { get; init; }

    /// <summary>
    /// The reason why the stream is in an unhealthy state, if applicable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailureReason")]
    public string? FailureReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetStreamForSegmentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssociatedAt.ValueEquals(other.AssociatedAt)
            && AssociatedSegments.ValueEquals(other.AssociatedSegments)
            && DomainName.ValueEquals(other.DomainName)
            && DestinationArn.ValueEquals(other.DestinationArn)
            && DestinationRoleArn.ValueEquals(other.DestinationRoleArn)
            && State.ValueEquals(other.State)
            && DisassociatedAt.ValueEquals(other.DisassociatedAt)
            && FailureReason.ValueEquals(other.FailureReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssociatedAt);
        hash.AddValue(AssociatedSegments);
        hash.AddValue(DomainName);
        hash.AddValue(DestinationArn);
        hash.AddValue(DestinationRoleArn);
        hash.AddValue(State);
        hash.AddValue(DisassociatedAt);
        hash.AddValue(FailureReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
