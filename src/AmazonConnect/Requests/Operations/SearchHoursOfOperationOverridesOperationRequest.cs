using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchHoursOfOperationOverrides operation.
/// </summary>
public sealed record SearchHoursOfOperationOverridesOperationRequest
{
    public SearchHoursOfOperationOverridesRequest? Body { get; init; }
}
