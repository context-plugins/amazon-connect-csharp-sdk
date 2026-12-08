using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchCases operation.
/// </summary>
public sealed record SearchCasesRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsCasesSearchRequest? Body { get; init; }
}
