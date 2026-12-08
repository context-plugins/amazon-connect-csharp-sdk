using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Configures the AttributeMatchingModel, you can either choose ONE_TO_ONE or MANY_TO_MANY.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AttributeMatchingModel>))]
public sealed class AttributeMatchingModel : OpenStringEnum<AttributeMatchingModel>
{
    private AttributeMatchingModel(string value) : base(value)
    {
    }

    public static readonly AttributeMatchingModel OneToOne = new("ONE_TO_ONE");

    public static readonly AttributeMatchingModel ManyToMany = new("MANY_TO_MANY");

    public TResult Match<TResult>(Func<TResult> onOneToOne,
        Func<TResult> onManyToMany,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OneToOne => onOneToOne(),
            _ when this == ManyToMany => onManyToMany(),
            _ => otherwise(Value)
        };

    public void Match(Action onOneToOne, Action onManyToMany, Action<string> otherwise)
    {
        if (this == OneToOne) onOneToOne();
        else if (this == ManyToMany) onManyToMany();
        else otherwise(Value);
    }
}
