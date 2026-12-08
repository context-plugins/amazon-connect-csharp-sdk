using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateCaseRuleResponse
{
    /// <summary>
    /// Unique identifier of a case rule.
    /// </summary>
    [JsonPropertyName("caseRuleId")]
    public required string CaseRuleId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of a case rule.
    /// </summary>
    [JsonPropertyName("caseRuleArn")]
    public required string CaseRuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
