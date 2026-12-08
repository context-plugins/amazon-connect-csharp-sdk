using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UsersStatusRequest
{
    /// <summary>
    /// The identifier of the agent status.
    /// </summary>
    [JsonPropertyName("AgentStatusId")]
    public required string AgentStatusId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
