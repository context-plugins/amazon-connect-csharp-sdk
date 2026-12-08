using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactFlowModulesAliasRequest
{
    /// <summary>
    /// The description of the alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The version of the flow module.
    /// </summary>
    [JsonPropertyName("ContactFlowModuleVersion")]
    public required int ContactFlowModuleVersion { get; init; }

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
