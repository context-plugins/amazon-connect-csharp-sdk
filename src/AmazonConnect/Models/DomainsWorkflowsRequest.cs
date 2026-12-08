using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainsWorkflowsRequest
{
    /// <summary>
    /// The type of workflow. The only supported value is APPFLOW_INTEGRATION.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WorkflowType")]
    public WorkflowType? WorkflowType { get; init; }

    /// <summary>
    /// Status of workflow execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceWorkflowsApi? Status { get; init; }

    /// <summary>
    /// Retrieve workflows started after timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryStartDate")]
    public DateTimeOffset? QueryStartDate { get; init; }

    /// <summary>
    /// Retrieve workflows ended after timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QueryEndDate")]
    public DateTimeOffset? QueryEndDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
