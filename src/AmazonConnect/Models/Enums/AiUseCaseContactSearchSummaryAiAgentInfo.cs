using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The use case or scenario for which the AI agent is involved in the contact. Valid values are AgentAssistance and SelfService.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AiUseCaseContactSearchSummaryAiAgentInfo>))]
public sealed class AiUseCaseContactSearchSummaryAiAgentInfo : OpenStringEnum<AiUseCaseContactSearchSummaryAiAgentInfo>
{
    private AiUseCaseContactSearchSummaryAiAgentInfo(string value) : base(value)
    {
    }

    public static readonly AiUseCaseContactSearchSummaryAiAgentInfo AgentAssistance = new("AgentAssistance");

    public static readonly AiUseCaseContactSearchSummaryAiAgentInfo SelfService = new("SelfService");

    public TResult Match<TResult>(Func<TResult> onAgentAssistance,
        Func<TResult> onSelfService,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AgentAssistance => onAgentAssistance(),
            _ when this == SelfService => onSelfService(),
            _ => otherwise(Value)
        };

    public void Match(Action onAgentAssistance, Action onSelfService, Action<string> otherwise)
    {
        if (this == AgentAssistance) onAgentAssistance();
        else if (this == SelfService) onSelfService();
        else otherwise(Value);
    }
}
