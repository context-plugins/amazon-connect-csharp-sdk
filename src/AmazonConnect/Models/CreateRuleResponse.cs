using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateRuleResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the rule.
    /// </summary>
    [JsonPropertyName("RuleArn")]
    public required string RuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the rule.
    /// </summary>
    [JsonPropertyName("RuleId")]
    public required string RuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
