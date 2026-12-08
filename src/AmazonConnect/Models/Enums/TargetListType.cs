using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of target list that will be used to filter the users.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetListType>))]
public sealed class TargetListType : OpenStringEnum<TargetListType>
{
    private TargetListType(string value) : base(value)
    {
    }

    public static readonly TargetListType Proficiencies = new("PROFICIENCIES");

    public TResult Match<TResult>(Func<TResult> onProficiencies, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Proficiencies => onProficiencies(),
            _ => otherwise(Value)
        };

    public void Match(Action onProficiencies, Action<string> otherwise)
    {
        if (this == Proficiencies) onProficiencies();
        else otherwise(Value);
    }
}
