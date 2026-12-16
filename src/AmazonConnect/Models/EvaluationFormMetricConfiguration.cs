using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationFormMetricConfiguration
{
    /// <summary>
    /// The type of metric. Currently, only BUSINESS_OUTCOME is supported.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("MetricType")]
    public string MetricType { get; private init; } = "BUSINESS_OUTCOME";

    /// <summary>
    /// The name of the metric. Valid values are: SALE_SUCCESS – Sale success. CSAT – Customer satisfaction. CHURN_PROPENSITY – Churn propensity. SELF_SERVICE_SUCCESS – Self-service success. PARTIAL_SELF_SERVICE_SUCCESS – Partial self-service success.
    /// </summary>
    [JsonPropertyName("MetricName")]
    public required string MetricName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
