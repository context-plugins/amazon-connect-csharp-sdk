using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterRegistrationJobApi;

/// <summary>
/// The inputs of the DescribeFraudsterRegistrationJob operation.
/// </summary>
public sealed record DescribeFraudsterRegistrationJobOperationRequest
{
    public required XAmzTargetAmazonConnectServiceFraudsterRegistrationJobApi XAmzTarget { get; init; }
}
