using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterApi;

/// <summary>
/// The inputs of the DeleteFraudster operation.
/// </summary>
public sealed record DeleteFraudsterOperationRequest
{
    public required XAmzTargetDeleteFraudster XAmzTarget { get; init; }
}
