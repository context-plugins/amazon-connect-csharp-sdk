using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AppflowIntegrationWorkflowMetrics
{
    /// <summary>
    /// Number of records processed in APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("RecordsProcessed")]
    public required int RecordsProcessed { get; init; }

    /// <summary>
    /// Total steps completed in APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("StepsCompleted")]
    public required int StepsCompleted { get; init; }

    /// <summary>
    /// Total steps in APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("TotalSteps")]
    public required int TotalSteps { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
