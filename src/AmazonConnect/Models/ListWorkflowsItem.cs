using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ListWorkflowsItem
{
    /// <summary>
    /// The type of workflow. The only supported value is APPFLOW_INTEGRATION.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("WorkflowType")]
    public string WorkflowType { get; private init; } = "APPFLOW_INTEGRATION";

    /// <summary>
    /// Unique identifier for the workflow.
    /// </summary>
    [JsonPropertyName("WorkflowId")]
    public required string WorkflowId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Status of workflow execution.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceWorkflowsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description for workflow execution status.
    /// </summary>
    [JsonPropertyName("StatusDescription")]
    public required string StatusDescription
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Creation timestamp for workflow.
    /// </summary>
    [JsonPropertyName("CreatedAt")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// Last updated timestamp for workflow.
    /// </summary>
    [JsonPropertyName("LastUpdatedAt")]
    public required DateTimeOffset LastUpdatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
