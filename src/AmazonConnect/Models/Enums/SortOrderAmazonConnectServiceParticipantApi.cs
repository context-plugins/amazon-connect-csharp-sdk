using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The sort order for the records. Default: DESCENDING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortOrderAmazonConnectServiceParticipantApi>))]
public sealed class SortOrderAmazonConnectServiceParticipantApi : OpenStringEnum<SortOrderAmazonConnectServiceParticipantApi>
{
    private SortOrderAmazonConnectServiceParticipantApi(string value) : base(value)
    {
    }

    public static readonly SortOrderAmazonConnectServiceParticipantApi Descending = new("DESCENDING");

    public static readonly SortOrderAmazonConnectServiceParticipantApi Ascending = new("ASCENDING");

    public TResult Match<TResult>(Func<TResult> onDescending,
        Func<TResult> onAscending,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Descending => onDescending(),
            _ when this == Ascending => onAscending(),
            _ => otherwise(Value)
        };

    public void Match(Action onDescending, Action onAscending, Action<string> otherwise)
    {
        if (this == Descending) onDescending();
        else if (this == Ascending) onAscending();
        else otherwise(Value);
    }
}
