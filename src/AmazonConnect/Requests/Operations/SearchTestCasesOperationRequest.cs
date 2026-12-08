using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchTestCases operation.
/// </summary>
public sealed record SearchTestCasesOperationRequest
{
    public SearchTestCasesRequest? Body { get; init; }
}
