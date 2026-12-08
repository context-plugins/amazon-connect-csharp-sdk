using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListReplicationFindingsResponse
{
    /// <summary>
    /// A list of replication findings for the requested resource type. Only findings that require your action are returned, so this list can be empty even when a drift count is nonzero. Results are paginated.
    /// </summary>
    [JsonPropertyName("ReplicationFindingsList")]
    public required IReadOnlyList<ReplicationFinding> ReplicationFindingsList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The approximate number of resources of the requested type that are not yet in sync, reported per Amazon Web Services Region. This count is independent of ReplicationFindingsList and can be higher than the number of findings returned. It is eventually consistent and can lag the current state of the instance. Each entry is the ApproximateDriftedResourceCount for one Region; a Region appears only when its count has been computed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApproximateDriftedResourceCounts")]
    public IReadOnlyList<ApproximateDriftedResourceCount>? ApproximateDriftedResourceCounts { get; init; }

    /// <summary>
    /// If there are additional results, this is the token for retrieving the next page of ReplicationFindingsList.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The replication status of the requested resource type in each Amazon Web Services Region across which the Connect Customer instance is deployed for Global Resiliency, with one entry per Region. This set describes the overall replication state for the request and is returned in full on every page of results, so it does not change as you paginate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResourceReplicationStatuses")]
    public IReadOnlyList<ResourceReplicationStatus>? ResourceReplicationStatuses { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListReplicationFindingsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationFindingsList.ValueEquals(other.ReplicationFindingsList)
            && ApproximateDriftedResourceCounts.ValueEquals(other.ApproximateDriftedResourceCounts)
            && NextToken.ValueEquals(other.NextToken)
            && ResourceReplicationStatuses.ValueEquals(other.ResourceReplicationStatuses)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationFindingsList);
        hash.AddValue(ApproximateDriftedResourceCounts);
        hash.AddValue(NextToken);
        hash.AddValue(ResourceReplicationStatuses);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
