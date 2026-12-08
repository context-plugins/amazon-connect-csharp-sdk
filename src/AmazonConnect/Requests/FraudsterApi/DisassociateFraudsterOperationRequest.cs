using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterApi;

/// <summary>
/// The inputs of the DisassociateFraudster operation.
/// </summary>
public sealed record DisassociateFraudsterOperationRequest
{
    public required XAmzTargetDisassociateFraudster XAmzTarget { get; init; }
}
