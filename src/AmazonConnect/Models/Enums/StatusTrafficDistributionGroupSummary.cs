using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the traffic distribution group. CREATION_IN_PROGRESS means the previous CreateTrafficDistributionGroup operation is still in progress and has not yet completed. ACTIVE means the previous CreateTrafficDistributionGroup operation has succeeded. CREATION_FAILED indicates that the previous CreateTrafficDistributionGroup operation has failed. PENDING_DELETION means the previous DeleteTrafficDistributionGroup operation is still in progress and has not yet completed. DELETION_FAILED means the previous DeleteTrafficDistributionGroup operation has failed. UPDATE_IN_PROGRESS means the prev
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusTrafficDistributionGroupSummary>))]
public sealed class StatusTrafficDistributionGroupSummary : OpenStringEnum<StatusTrafficDistributionGroupSummary>
{
    private StatusTrafficDistributionGroupSummary(string value) : base(value)
    {
    }

    public static readonly StatusTrafficDistributionGroupSummary CreationInProgress = new("CREATION_IN_PROGRESS");

    public static readonly StatusTrafficDistributionGroupSummary Active = new("ACTIVE");

    public static readonly StatusTrafficDistributionGroupSummary CreationFailed = new("CREATION_FAILED");

    public static readonly StatusTrafficDistributionGroupSummary PendingDeletion = new("PENDING_DELETION");

    public static readonly StatusTrafficDistributionGroupSummary DeletionFailed = new("DELETION_FAILED");

    public static readonly StatusTrafficDistributionGroupSummary UpdateInProgress = new("UPDATE_IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onCreationInProgress,
        Func<TResult> onActive,
        Func<TResult> onCreationFailed,
        Func<TResult> onPendingDeletion,
        Func<TResult> onDeletionFailed,
        Func<TResult> onUpdateInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreationInProgress => onCreationInProgress(),
            _ when this == Active => onActive(),
            _ when this == CreationFailed => onCreationFailed(),
            _ when this == PendingDeletion => onPendingDeletion(),
            _ when this == DeletionFailed => onDeletionFailed(),
            _ when this == UpdateInProgress => onUpdateInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreationInProgress,
        Action onActive,
        Action onCreationFailed,
        Action onPendingDeletion,
        Action onDeletionFailed,
        Action onUpdateInProgress,
        Action<string> otherwise)
    {
        if (this == CreationInProgress) onCreationInProgress();
        else if (this == Active) onActive();
        else if (this == CreationFailed) onCreationFailed();
        else if (this == PendingDeletion) onPendingDeletion();
        else if (this == DeletionFailed) onDeletionFailed();
        else if (this == UpdateInProgress) onUpdateInProgress();
        else otherwise(Value);
    }
}
