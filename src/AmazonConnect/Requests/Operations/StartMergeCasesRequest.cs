using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the StartMergeCases operation.
/// </summary>
public sealed record StartMergeCasesRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of the primary case. The primary case remains active and receives the merged field values and related items. The cases can use different templates, and the primary case keeps its template.
    /// </summary>
    public required string CaseId { get; init; }

    public DomainsCasesMergeRequest? Body { get; init; }
}
