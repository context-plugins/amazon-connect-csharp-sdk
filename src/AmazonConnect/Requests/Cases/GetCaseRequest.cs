using AmazonConnect.Models;

namespace AmazonConnect.Requests.Cases;

/// <summary>
/// The inputs of the GetCase operation.
/// </summary>
public sealed record GetCaseRequest
{
    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsCasesRequestGetCase? Body { get; init; }
}
