using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of profile used to describe the customer.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PartyType>))]
public sealed class PartyType : OpenStringEnum<PartyType>
{
    private PartyType(string value) : base(value)
    {
    }

    public static readonly PartyType Individual = new("INDIVIDUAL");

    public static readonly PartyType Business = new("BUSINESS");

    public static readonly PartyType Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onIndividual,
        Func<TResult> onBusiness,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Individual => onIndividual(),
            _ when this == Business => onBusiness(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onIndividual, Action onBusiness, Action onOther, Action<string> otherwise)
    {
        if (this == Individual) onIndividual();
        else if (this == Business) onBusiness();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
