using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AiAgentInfo
{
    /// <summary>
    /// The use case or scenario for which the AI agent is involved in the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiUseCase")]
    public AiUseCase? AiUseCase { get; init; }

    /// <summary>
    /// The unique identifier that specifies both the AI agent ID and its version number that was involved in the contact
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgentVersionId")]
    public string? AiAgentVersionId { get; init; }

    /// <summary>
    /// A boolean flag indicating whether the contact initially handled by this AI agent was escalated to a human agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgentEscalated")]
    public bool? AiAgentEscalated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
