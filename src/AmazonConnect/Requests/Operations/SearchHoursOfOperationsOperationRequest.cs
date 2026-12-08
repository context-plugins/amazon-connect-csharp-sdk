using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchHoursOfOperations operation.
/// </summary>
public sealed record SearchHoursOfOperationsOperationRequest
{
    public SearchHoursOfOperationsRequest? Body { get; init; }
}
