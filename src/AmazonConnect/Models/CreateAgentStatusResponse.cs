using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateAgentStatusResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the agent status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentStatusARN")]
    public string? AgentStatusArn { get; init; }

    /// <summary>
    /// The identifier of the agent status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AgentStatusId")]
    public string? AgentStatusId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
