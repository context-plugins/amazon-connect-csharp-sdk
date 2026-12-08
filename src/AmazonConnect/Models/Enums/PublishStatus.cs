using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The publish status of the rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PublishStatus>))]
public sealed class PublishStatus : OpenStringEnum<PublishStatus>
{
    private PublishStatus(string value) : base(value)
    {
    }

    public static readonly PublishStatus Draft = new("DRAFT");

    public static readonly PublishStatus Published = new("PUBLISHED");

    public TResult Match<TResult>(Func<TResult> onDraft, Func<TResult> onPublished, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Draft => onDraft(),
            _ when this == Published => onPublished(),
            _ => otherwise(Value)
        };

    public void Match(Action onDraft, Action onPublished, Action<string> otherwise)
    {
        if (this == Draft) onDraft();
        else if (this == Published) onPublished();
        else otherwise(Value);
    }
}
