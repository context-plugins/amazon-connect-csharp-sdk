using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// How the auto-merging process should resolve conflicts between different profiles. RECENCY: Uses the data that was most recently updated. SOURCE: Uses the data from a specific source. For example, if a company has been aquired or two departments have merged, data from the specified source is used. If two duplicate profiles are from the same source, then RECENCY is used again.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConflictResolvingModel>))]
public sealed class ConflictResolvingModel : OpenStringEnum<ConflictResolvingModel>
{
    private ConflictResolvingModel(string value) : base(value)
    {
    }

    public static readonly ConflictResolvingModel Recency = new("RECENCY");

    public static readonly ConflictResolvingModel Source = new("SOURCE");

    public TResult Match<TResult>(Func<TResult> onRecency, Func<TResult> onSource, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Recency => onRecency(),
            _ when this == Source => onSource(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecency, Action onSource, Action<string> otherwise)
    {
        if (this == Recency) onRecency();
        else if (this == Source) onSource();
        else otherwise(Value);
    }
}
