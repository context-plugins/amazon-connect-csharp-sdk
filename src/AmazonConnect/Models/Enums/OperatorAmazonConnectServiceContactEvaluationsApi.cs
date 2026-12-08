using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The operator to be used to be applied to operands if more than one provided.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OperatorAmazonConnectServiceContactEvaluationsApi>))]
public sealed class OperatorAmazonConnectServiceContactEvaluationsApi : OpenStringEnum<OperatorAmazonConnectServiceContactEvaluationsApi>
{
    private OperatorAmazonConnectServiceContactEvaluationsApi(string value) : base(value)
    {
    }

    public static readonly OperatorAmazonConnectServiceContactEvaluationsApi Or = new("OR");

    public static readonly OperatorAmazonConnectServiceContactEvaluationsApi And = new("AND");

    public TResult Match<TResult>(Func<TResult> onOr, Func<TResult> onAnd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Or => onOr(),
            _ when this == And => onAnd(),
            _ => otherwise(Value)
        };

    public void Match(Action onOr, Action onAnd, Action<string> otherwise)
    {
        if (this == Or) onOr();
        else if (this == And) onAnd();
        else otherwise(Value);
    }
}
