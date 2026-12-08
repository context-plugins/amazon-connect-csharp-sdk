using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record MatchingResponse
{
    /// <summary>
    /// The flag that enables the matching process of duplicate profiles.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("JobSchedule")]
    public JobSchedule? JobSchedule { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoMerging")]
    public AutoMerging? AutoMerging { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExportingConfig")]
    public ExportingConfig? ExportingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
