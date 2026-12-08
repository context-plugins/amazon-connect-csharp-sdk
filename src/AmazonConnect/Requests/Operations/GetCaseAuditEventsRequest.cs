using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCaseAuditEvents operation.
/// </summary>
public sealed record GetCaseAuditEventsRequest
{
    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }

    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsCasesAuditHistoryRequest? Body { get; init; }
}
