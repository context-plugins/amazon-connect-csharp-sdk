using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterRegistrationJobApi;

/// <summary>
/// The inputs of the StartFraudsterRegistrationJob operation.
/// </summary>
public sealed record StartFraudsterRegistrationJobOperationRequest
{
    public required XAmzTargetStartFraudsterRegistrationJob XAmzTarget { get; init; }
}
