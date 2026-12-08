using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterApi;

/// <summary>
/// The inputs of the DescribeFraudster operation.
/// </summary>
public sealed record DescribeFraudsterOperationRequest
{
    public required XAmzTargetDescribeFraudster XAmzTarget { get; init; }
}
