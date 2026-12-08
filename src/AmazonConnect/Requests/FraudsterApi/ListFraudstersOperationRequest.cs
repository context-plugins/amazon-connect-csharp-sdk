using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FraudsterApi;

/// <summary>
/// The inputs of the ListFraudsters operation.
/// </summary>
public sealed record ListFraudstersOperationRequest
{
    public required XAmzTargetListFraudsters XAmzTarget { get; init; }
}
