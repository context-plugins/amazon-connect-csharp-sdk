using AmazonConnect.Models;

namespace AmazonConnect.Requests.Cases;

/// <summary>
/// The inputs of the CreateCase operation.
/// </summary>
public sealed record CreateCaseRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsCasesRequest? Body { get; init; }
}
