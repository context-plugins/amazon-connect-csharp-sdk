using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormItemEnablementConfiguration
{
    [JsonPropertyName("Condition")]
    public required EvaluationFormItemEnablementCondition Condition
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An enablement action that if condition is satisfied.
    /// </summary>
    [JsonPropertyName("Action")]
    public required ActionEnum Action
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An enablement action that if condition is not satisfied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultAction")]
    public DefaultAction? DefaultAction { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
