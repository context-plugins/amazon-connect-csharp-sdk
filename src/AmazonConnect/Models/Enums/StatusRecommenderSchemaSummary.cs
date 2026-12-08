using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The current operational status of the recommender schema.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusRecommenderSchemaSummary>))]
public sealed class StatusRecommenderSchemaSummary : OpenStringEnum<StatusRecommenderSchemaSummary>
{
    private StatusRecommenderSchemaSummary(string value) : base(value)
    {
    }

    public static readonly StatusRecommenderSchemaSummary Active = new("ACTIVE");

    public static readonly StatusRecommenderSchemaSummary Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onDeleting, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onDeleting, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
