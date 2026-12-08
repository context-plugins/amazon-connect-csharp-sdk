using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateCaseResponse
{
    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    [JsonPropertyName("caseId")]
    public required string CaseId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the case.
    /// </summary>
    [JsonPropertyName("caseArn")]
    public required string CaseArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
