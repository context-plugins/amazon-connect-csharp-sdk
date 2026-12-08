using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of hierarchy group match.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HierarchyGroupMatchType>))]
public sealed class HierarchyGroupMatchType : OpenStringEnum<HierarchyGroupMatchType>
{
    private HierarchyGroupMatchType(string value) : base(value)
    {
    }

    public static readonly HierarchyGroupMatchType Exact = new("EXACT");

    public static readonly HierarchyGroupMatchType WithChildGroups = new("WITH_CHILD_GROUPS");

    public TResult Match<TResult>(Func<TResult> onExact,
        Func<TResult> onWithChildGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Exact => onExact(),
            _ when this == WithChildGroups => onWithChildGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onExact, Action onWithChildGroups, Action<string> otherwise)
    {
        if (this == Exact) onExact();
        else if (this == WithChildGroups) onWithChildGroups();
        else otherwise(Value);
    }
}
