using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Applies a filter to include profile history records only with the specified ActionType value in the response.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionTypeDomainsProfilesHistoryRecordsRequest>))]
public sealed class ActionTypeDomainsProfilesHistoryRecordsRequest : OpenStringEnum<ActionTypeDomainsProfilesHistoryRecordsRequest>
{
    private ActionTypeDomainsProfilesHistoryRecordsRequest(string value) : base(value)
    {
    }

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest AddedProfileKey = new("ADDED_PROFILE_KEY");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest DeletedProfileKey = new(
        "DELETED_PROFILE_KEY");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest Created = new("CREATED");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest Updated = new("UPDATED");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest Ingested = new("INGESTED");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest DeletedByCustomer = new(
        "DELETED_BY_CUSTOMER");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest Expired = new("EXPIRED");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest Merged = new("MERGED");

    public static readonly ActionTypeDomainsProfilesHistoryRecordsRequest DeletedByMerge = new("DELETED_BY_MERGE");

    public TResult Match<TResult>(Func<TResult> onAddedProfileKey,
        Func<TResult> onDeletedProfileKey,
        Func<TResult> onCreated,
        Func<TResult> onUpdated,
        Func<TResult> onIngested,
        Func<TResult> onDeletedByCustomer,
        Func<TResult> onExpired,
        Func<TResult> onMerged,
        Func<TResult> onDeletedByMerge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AddedProfileKey => onAddedProfileKey(),
            _ when this == DeletedProfileKey => onDeletedProfileKey(),
            _ when this == Created => onCreated(),
            _ when this == Updated => onUpdated(),
            _ when this == Ingested => onIngested(),
            _ when this == DeletedByCustomer => onDeletedByCustomer(),
            _ when this == Expired => onExpired(),
            _ when this == Merged => onMerged(),
            _ when this == DeletedByMerge => onDeletedByMerge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAddedProfileKey,
        Action onDeletedProfileKey,
        Action onCreated,
        Action onUpdated,
        Action onIngested,
        Action onDeletedByCustomer,
        Action onExpired,
        Action onMerged,
        Action onDeletedByMerge,
        Action<string> otherwise)
    {
        if (this == AddedProfileKey) onAddedProfileKey();
        else if (this == DeletedProfileKey) onDeletedProfileKey();
        else if (this == Created) onCreated();
        else if (this == Updated) onUpdated();
        else if (this == Ingested) onIngested();
        else if (this == DeletedByCustomer) onDeletedByCustomer();
        else if (this == Expired) onExpired();
        else if (this == Merged) onMerged();
        else if (this == DeletedByMerge) onDeletedByMerge();
        else otherwise(Value);
    }
}
