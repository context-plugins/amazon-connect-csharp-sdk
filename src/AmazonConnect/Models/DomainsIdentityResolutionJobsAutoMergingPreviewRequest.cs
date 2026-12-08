using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsIdentityResolutionJobsAutoMergingPreviewRequest
{
    [JsonPropertyName("Consolidation")]
    public required Consolidation Consolidation
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("ConflictResolution")]
    public required ConflictResolution ConflictResolution
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Minimum confidence score required for profiles within a matching group to be merged during the auto-merge process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinAllowedConfidenceScoreForMerging")]
    public double? MinAllowedConfidenceScoreForMerging { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
