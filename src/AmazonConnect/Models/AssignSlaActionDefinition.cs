using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AssignSlaActionDefinition
{
    /// <summary>
    /// Type of SLA assignment.
    /// </summary>
    [JsonPropertyName("SlaAssignmentType")]
    public string SlaAssignmentType { get; } = "CASES";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaseSlaConfiguration")]
    public CaseSlaConfiguration? CaseSlaConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
