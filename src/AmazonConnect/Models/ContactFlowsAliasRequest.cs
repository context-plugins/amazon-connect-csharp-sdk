using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactFlowsAliasRequest
{
    /// <summary>
    /// The description of the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version of the flow.
    /// </summary>
    [JsonPropertyName("ContactFlowVersion")]
    public required int ContactFlowVersion { get; init; }

    /// <summary>
    /// The name of the alias.
    /// </summary>
    [JsonPropertyName("AliasName")]
    public required string AliasName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
