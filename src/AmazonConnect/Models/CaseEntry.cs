using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CaseEntry
{
    /// <summary>
    /// Unique identifier of the case in UUID format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaseId")]
    public string? CaseId { get; init; }

    /// <summary>
    /// A friendly number for the case. Reference numbers are not guaranteed to be unique.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaseReferenceNumber")]
    public string? CaseReferenceNumber { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
