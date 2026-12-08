using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record AiAgentSearchCriteria
{
    /// <summary>
    /// ID of the AI Agent that was involved in the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// Version of the AI agent that was involved in the contact. ID is required if VersionNumber is passed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionNumber")]
    public int? VersionNumber { get; init; }

    /// <summary>
    /// A boolean flag indicating whether the contact initially handled by this AI agent was escalated to a human agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiAgentEscalated")]
    public bool? AiAgentEscalated { get; init; }

    /// <summary>
    /// The use case or scenario for which the AI agent is involved in the contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AiUseCase")]
    public AiUseCaseAiAgentSearchCriteria? AiUseCase { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
