using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The unit of time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Unit>))]
public sealed class Unit : OpenStringEnum<Unit>
{
    private Unit(string value) : base(value)
    {
    }

    public static readonly Unit Days = new("DAYS");

    public TResult Match<TResult>(Func<TResult> onDays, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Days => onDays(),
            _ => otherwise(Value)
        };

    public void Match(Action onDays, Action<string> otherwise)
    {
        if (this == Days) onDays();
        else otherwise(Value);
    }
}
