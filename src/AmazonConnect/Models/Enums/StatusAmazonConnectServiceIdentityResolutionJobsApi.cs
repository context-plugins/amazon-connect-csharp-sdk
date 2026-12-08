using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The status of the Identity Resolution Job. PENDING: The Identity Resolution Job is scheduled but has not started yet. If you turn off the Identity Resolution feature in your domain, jobs in the PENDING state are deleted. PREPROCESSING: The Identity Resolution Job is loading your data. FIND_MATCHING: The Identity Resolution Job is using the machine learning model to identify profiles that belong to the same matching group. MERGING: The Identity Resolution Job is merging duplicate profiles. COMPLETED: The Identity Resolution Job completed successfully. PARTIAL_SUCCESS: There's a system error and
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonConnectServiceIdentityResolutionJobsApi>))]
public sealed class StatusAmazonConnectServiceIdentityResolutionJobsApi : OpenStringEnum<StatusAmazonConnectServiceIdentityResolutionJobsApi>
{
    private StatusAmazonConnectServiceIdentityResolutionJobsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi Pending = new("PENDING");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi Preprocessing = new("PREPROCESSING");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi FindMatching = new("FIND_MATCHING");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi Merging = new("MERGING");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi Completed = new("COMPLETED");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi PartialSuccess = new("PARTIAL_SUCCESS");

    public static readonly StatusAmazonConnectServiceIdentityResolutionJobsApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onPreprocessing,
        Func<TResult> onFindMatching,
        Func<TResult> onMerging,
        Func<TResult> onCompleted,
        Func<TResult> onPartialSuccess,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Preprocessing => onPreprocessing(),
            _ when this == FindMatching => onFindMatching(),
            _ when this == Merging => onMerging(),
            _ when this == Completed => onCompleted(),
            _ when this == PartialSuccess => onPartialSuccess(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onPreprocessing,
        Action onFindMatching,
        Action onMerging,
        Action onCompleted,
        Action onPartialSuccess,
        Action onFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Preprocessing) onPreprocessing();
        else if (this == FindMatching) onFindMatching();
        else if (this == Merging) onMerging();
        else if (this == Completed) onCompleted();
        else if (this == PartialSuccess) onPartialSuccess();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
