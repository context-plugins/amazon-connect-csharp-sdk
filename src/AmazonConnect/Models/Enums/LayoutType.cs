using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of layout that can be used to view data under a Customer Profiles domain.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LayoutType>))]
public sealed class LayoutType : OpenStringEnum<LayoutType>
{
    private LayoutType(string value) : base(value)
    {
    }

    public static readonly LayoutType ProfileExplorer = new("PROFILE_EXPLORER");

    public TResult Match<TResult>(Func<TResult> onProfileExplorer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ProfileExplorer => onProfileExplorer(),
            _ => otherwise(Value)
        };

    public void Match(Action onProfileExplorer, Action<string> otherwise)
    {
        if (this == ProfileExplorer) onProfileExplorer();
        else otherwise(Value);
    }
}
