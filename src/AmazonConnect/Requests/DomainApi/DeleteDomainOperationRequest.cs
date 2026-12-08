namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the DeleteDomain operation.
/// </summary>
public sealed record DeleteDomainOperationRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }
}
