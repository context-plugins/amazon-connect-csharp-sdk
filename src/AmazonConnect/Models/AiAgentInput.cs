using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AiAgentInput
{
    /// <summary>
    /// The identifier of the AI agent that participates in the contact.
    /// </summary>
    [JsonPropertyName("AiAgentId")]
    public required string AiAgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
