using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AssignSlaActionDefinition
{
    /// <summary>
    /// Type of SLA assignment.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("SlaAssignmentType")]
    public string SlaAssignmentType { get; private init; } = "CASES";

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CaseSlaConfiguration")]
    public CaseSlaConfiguration? CaseSlaConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
