using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the EvaluateSession operation.
/// </summary>
public sealed record EvaluateSessionOperationRequest
{
    public required XAmzTargetAmazonConnectServiceOperationsApi XAmzTarget { get; init; }
}
