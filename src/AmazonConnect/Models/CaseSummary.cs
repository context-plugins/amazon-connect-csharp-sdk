using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CaseSummary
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
    /// A unique identifier of a template.
    /// </summary>
    [JsonPropertyName("templateId")]
    public required string TemplateId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
