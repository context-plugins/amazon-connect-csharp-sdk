using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DisconnectDetails
{
    /// <summary>
    /// Indicates the potential disconnection issues for a call. This field is not populated if the service does not detect potential issues.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PotentialDisconnectIssue")]
    public string? PotentialDisconnectIssue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
