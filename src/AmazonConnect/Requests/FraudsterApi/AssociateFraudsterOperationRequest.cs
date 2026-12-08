using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterApi;

/// <summary>
/// The inputs of the AssociateFraudster operation.
/// </summary>
public sealed record AssociateFraudsterOperationRequest
{
    public required XAmzTargetAmazonConnectServiceFraudsterApi XAmzTarget { get; init; }
}
