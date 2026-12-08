using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchContactEvaluations operation.
/// </summary>
public sealed record SearchContactEvaluationsOperationRequest
{
    public SearchContactEvaluationsRequest? Body { get; init; }
}
