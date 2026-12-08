using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Specify the type of matching to get similar profiles for.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MatchTypeAmazonConnectServiceOperationsApi>))]
public sealed class MatchTypeAmazonConnectServiceOperationsApi : OpenStringEnum<MatchTypeAmazonConnectServiceOperationsApi>
{
    private MatchTypeAmazonConnectServiceOperationsApi(string value) : base(value)
    {
    }

    public static readonly MatchTypeAmazonConnectServiceOperationsApi RuleBasedMatching = new("RULE_BASED_MATCHING");

    public static readonly MatchTypeAmazonConnectServiceOperationsApi MlBasedMatching = new("ML_BASED_MATCHING");

    public TResult Match<TResult>(Func<TResult> onRuleBasedMatching,
        Func<TResult> onMlBasedMatching,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RuleBasedMatching => onRuleBasedMatching(),
            _ when this == MlBasedMatching => onMlBasedMatching(),
            _ => otherwise(Value)
        };

    public void Match(Action onRuleBasedMatching, Action onMlBasedMatching, Action<string> otherwise)
    {
        if (this == RuleBasedMatching) onRuleBasedMatching();
        else if (this == MlBasedMatching) onMlBasedMatching();
        else otherwise(Value);
    }
}
