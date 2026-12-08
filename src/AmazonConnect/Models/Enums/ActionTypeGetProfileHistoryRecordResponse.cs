using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The action type of the profile history record.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ActionTypeGetProfileHistoryRecordResponse>))]
public sealed class ActionTypeGetProfileHistoryRecordResponse : OpenStringEnum<ActionTypeGetProfileHistoryRecordResponse>
{
    private ActionTypeGetProfileHistoryRecordResponse(string value) : base(value)
    {
    }

    public static readonly ActionTypeGetProfileHistoryRecordResponse AddedProfileKey = new("ADDED_PROFILE_KEY");

    public static readonly ActionTypeGetProfileHistoryRecordResponse DeletedProfileKey = new("DELETED_PROFILE_KEY");

    public static readonly ActionTypeGetProfileHistoryRecordResponse Created = new("CREATED");

    public static readonly ActionTypeGetProfileHistoryRecordResponse Updated = new("UPDATED");

    public static readonly ActionTypeGetProfileHistoryRecordResponse Ingested = new("INGESTED");

    public static readonly ActionTypeGetProfileHistoryRecordResponse DeletedByCustomer = new("DELETED_BY_CUSTOMER");

    public static readonly ActionTypeGetProfileHistoryRecordResponse Expired = new("EXPIRED");

    public static readonly ActionTypeGetProfileHistoryRecordResponse Merged = new("MERGED");

    public static readonly ActionTypeGetProfileHistoryRecordResponse DeletedByMerge = new("DELETED_BY_MERGE");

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
