using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ResultsSummary
{
    /// <summary>
    /// The number of records that were updated during the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedRecords")]
    public int? UpdatedRecords { get; init; }

    /// <summary>
    /// The number of records that were newly created during the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedRecords")]
    public int? CreatedRecords { get; init; }

    /// <summary>
    /// The number of records that failed to be processed during the upload job.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedRecords")]
    public int? FailedRecords { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
