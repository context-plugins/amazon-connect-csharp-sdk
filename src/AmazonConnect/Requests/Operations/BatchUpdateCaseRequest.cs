using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchUpdateCase operation.
/// </summary>
public sealed record BatchUpdateCaseRequest
{
    public CasesBatchUpdateCaseRequest? Body { get; init; }
}
