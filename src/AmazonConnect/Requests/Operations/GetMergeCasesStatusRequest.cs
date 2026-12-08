namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetMergeCasesStatus operation.
/// </summary>
public sealed record GetMergeCasesStatusRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of the case. This can be the primary case or the secondary case of a merge.
    /// </summary>
    public required string CaseId { get; init; }
}
