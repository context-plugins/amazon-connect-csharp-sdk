using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Marks a template as ACTIVE or INACTIVE for a task to refer to it. Tasks can only be created from ACTIVE templates. If a template is marked as INACTIVE, then a task that refers to this template cannot be created.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceTaskApi>))]
public sealed class StatusAmazonConnectServiceTaskApi : OpenStringEnum<StatusAmazonConnectServiceTaskApi>
{
    private StatusAmazonConnectServiceTaskApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceTaskApi Active = new("ACTIVE");

    public static readonly StatusAmazonConnectServiceTaskApi Inactive = new("INACTIVE");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onInactive, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onInactive, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else otherwise(Value);
    }
}
