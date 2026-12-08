using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactSearchSummaryAiAgentInfo
{
    /// <summary>
    /// The unique identifier that specifies both the AI agent ID and its version number that was involved in the contact.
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

    /// <summary>
    /// The use case or scenario for which the AI agent is involved in the contact. Valid values are AgentAssistance and SelfService.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiUseCase")]
    public AiUseCaseContactSearchSummaryAiAgentInfo? AiUseCase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
