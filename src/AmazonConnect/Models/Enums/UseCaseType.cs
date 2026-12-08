using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of use case to associate to the integration association. Each integration association can have only one of each use case type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UseCaseType>))]
public sealed class UseCaseType : OpenStringEnum<UseCaseType>
{
    private UseCaseType(string value) : base(value)
    {
    }

    public static readonly UseCaseType RulesEvaluation = new("RULES_EVALUATION");

    public static readonly UseCaseType ConnectCampaigns = new("CONNECT_CAMPAIGNS");

    public TResult Match<TResult>(Func<TResult> onRulesEvaluation,
        Func<TResult> onConnectCampaigns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RulesEvaluation => onRulesEvaluation(),
            _ when this == ConnectCampaigns => onConnectCampaigns(),
            _ => otherwise(Value)
        };

    public void Match(Action onRulesEvaluation, Action onConnectCampaigns, Action<string> otherwise)
    {
        if (this == RulesEvaluation) onRulesEvaluation();
        else if (this == ConnectCampaigns) onConnectCampaigns();
        else otherwise(Value);
    }
}
