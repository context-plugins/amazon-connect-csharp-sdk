using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The severity of the finding. Valid values: WARNING, ERROR.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Severity>))]
public sealed class Severity : OpenStringEnum<Severity>
{
    private Severity(string value) : base(value)
    {
    }

    public static readonly Severity Warning = new("WARNING");

    public static readonly Severity Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onWarning, Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Warning => onWarning(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onWarning, Action onError, Action<string> otherwise)
    {
        if (this == Warning) onWarning();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
