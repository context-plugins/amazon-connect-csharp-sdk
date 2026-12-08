using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ReplicationConfiguration
{
    /// <summary>
    /// A list of replication status summaries. The summaries contain details about the replication of configuration information for Connect Customer resources, for each Amazon Web Services Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationStatusSummaryList")]
    public IReadOnlyList<ReplicationStatusSummary>? ReplicationStatusSummaryList { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the source Connect Customer instance was created. This is the Region where the ReplicateInstance API was called to start the replication process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceRegion")]
    public string? SourceRegion { get; init; }

    /// <summary>
    /// The URL that is used to sign-in to your Connect Customer instance according to your traffic distribution group configuration. For more information about sign-in and traffic distribution groups, see Important things to know in the Create traffic distribution groups topic in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalSignInEndpoint")]
    public string? GlobalSignInEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationStatusSummaryList.ValueEquals(other.ReplicationStatusSummaryList)
            && SourceRegion.ValueEquals(other.SourceRegion)
            && GlobalSignInEndpoint.ValueEquals(other.GlobalSignInEndpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationStatusSummaryList);
        hash.AddValue(SourceRegion);
        hash.AddValue(GlobalSignInEndpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
