using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactAnalysisReferenceState
{
    /// <summary>
    /// The status of conversational analytics processing for the contact. Valid values: REQUESTED – Analysis has been requested for the contact and has not finished. COMPLETED – Analysis finished successfully. FAILED – Analysis did not finish successfully. See StatusReason for the cause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The reason for the current analysis status. This value is populated only when the status is FAILED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
