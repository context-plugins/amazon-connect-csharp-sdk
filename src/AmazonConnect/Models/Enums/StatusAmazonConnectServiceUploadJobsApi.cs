using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status describing the status for the upload job. The following are Valid Values: CREATED: The upload job has been created, but has not started processing yet. IN_PROGRESS: The upload job is currently in progress, ingesting and processing the profile data. PARTIALLY_SUCCEEDED: The upload job has successfully completed the ingestion and processing of all profile data. SUCCEEDED: The upload job has successfully completed the ingestion and processing of all profile data. FAILED: The upload job has failed to complete. STOPPED: The upload job has been manually stopped or terminated before comple
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceUploadJobsApi>))]
public sealed class StatusAmazonConnectServiceUploadJobsApi : OpenStringEnum<StatusAmazonConnectServiceUploadJobsApi>
{
    private StatusAmazonConnectServiceUploadJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceUploadJobsApi Created = new("CREATED");

    public static readonly StatusAmazonConnectServiceUploadJobsApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAmazonConnectServiceUploadJobsApi PartiallySucceeded = new("PARTIALLY_SUCCEEDED");

    public static readonly StatusAmazonConnectServiceUploadJobsApi Succeeded = new("SUCCEEDED");

    public static readonly StatusAmazonConnectServiceUploadJobsApi Failed = new("FAILED");

    public static readonly StatusAmazonConnectServiceUploadJobsApi Stopped = new("STOPPED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onInProgress,
        Func<TResult> onPartiallySucceeded,
        Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onStopped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == InProgress => onInProgress(),
            _ when this == PartiallySucceeded => onPartiallySucceeded(),
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == Stopped => onStopped(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated,
        Action onInProgress,
        Action onPartiallySucceeded,
        Action onSucceeded,
        Action onFailed,
        Action onStopped,
        Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == InProgress) onInProgress();
        else if (this == PartiallySucceeded) onPartiallySucceeded();
        else if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == Stopped) onStopped();
        else otherwise(Value);
    }
}
