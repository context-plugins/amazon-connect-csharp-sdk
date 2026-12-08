using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The visibility setting of the workspace.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Visibility>))]
public sealed class Visibility : OpenStringEnum<Visibility>
{
    private Visibility(string value) : base(value)
    {
    }

    public static readonly Visibility All = new("ALL");

    public static readonly Visibility Assigned = new("ASSIGNED");

    public static readonly Visibility None = new("NONE");

    public TResult Match<TResult>(Func<TResult> onAll,
        Func<TResult> onAssigned,
        Func<TResult> onNone,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == All => onAll(),
            _ when this == Assigned => onAssigned(),
            _ when this == None => onNone(),
            _ => otherwise(Value)
        };

    public void Match(Action onAll, Action onAssigned, Action onNone, Action<string> otherwise)
    {
        if (this == All) onAll();
        else if (this == Assigned) onAssigned();
        else if (this == None) onNone();
        else otherwise(Value);
    }
}
