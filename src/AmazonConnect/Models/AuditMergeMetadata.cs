using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AuditMergeMetadata
{
    /// <summary>
    /// The unique identifier of the merge. All audit events produced by the same merge, on both cases, have the same value. Use it to group the changes that a merge made.
    /// </summary>
    [JsonPropertyName("mergeEventId")]
    public required string MergeEventId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the primary case of the merge.
    /// </summary>
    [JsonPropertyName("primaryCaseId")]
    public required string PrimaryCaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of the secondary case of the merge.
    /// </summary>
    [JsonPropertyName("secondaryCaseId")]
    public required string SecondaryCaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
