using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterRegistrationJobApi;

/// <summary>
/// The inputs of the ListFraudsterRegistrationJobs operation.
/// </summary>
public sealed record ListFraudsterRegistrationJobsOperationRequest
{
    public required XAmzTargetListFraudsterRegistrationJobs XAmzTarget { get; init; }
}
