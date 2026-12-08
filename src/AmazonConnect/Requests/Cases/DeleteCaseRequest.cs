namespace AmazonConnect.Requests.Cases;

/// <summary>
/// The inputs of the DeleteCase operation.
/// </summary>
public sealed record DeleteCaseRequest
{
    /// <summary>
    /// A unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// A unique identifier of the case.
    /// </summary>
    public required string CaseId { get; init; }
}
