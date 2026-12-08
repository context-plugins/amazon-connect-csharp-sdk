using AmazonConnect.Models;

namespace AmazonConnect.Requests.Cases;

/// <summary>
/// The inputs of the UpdateCase operation.
/// </summary>
public sealed record UpdateCaseRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    public DomainsCasesRequestUpdateCase? Body { get; init; }
}
