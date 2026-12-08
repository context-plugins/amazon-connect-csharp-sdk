using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AppflowIntegrationWorkflowStep
{
    /// <summary>
    /// Name of the flow created during execution of workflow step. APPFLOW_INTEGRATION workflow type creates an appflow flow during workflow step execution on the customers behalf.
    /// </summary>
    [JsonPropertyName("FlowName")]
    public required string FlowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Workflow step status for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceOperationsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Message indicating execution of workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("ExecutionMessage")]
    public required string ExecutionMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total number of records processed during execution of workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("RecordsProcessed")]
    public required int RecordsProcessed { get; init; }

    /// <summary>
    /// Start datetime of records pulled in batch during execution of workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("BatchRecordsStartTime")]
    public required string BatchRecordsStartTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// End datetime of records pulled in batch during execution of workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("BatchRecordsEndTime")]
    public required string BatchRecordsEndTime
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation timestamp of workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Last updated timestamp for workflow step for APPFLOW_INTEGRATION workflow.
    /// </summary>
    [JsonPropertyName("LastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
