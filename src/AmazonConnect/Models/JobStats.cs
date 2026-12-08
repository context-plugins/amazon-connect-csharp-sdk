using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record JobStats
{
    /// <summary>
    /// The number of profiles reviewed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfProfilesReviewed")]
    public int? NumberOfProfilesReviewed { get; init; }

    /// <summary>
    /// The number of matches found.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfMatchesFound")]
    public int? NumberOfMatchesFound { get; init; }

    /// <summary>
    /// The number of merges completed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfMergesDone")]
    public int? NumberOfMergesDone { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
