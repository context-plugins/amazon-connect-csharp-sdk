namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the GetDomain operation.
/// </summary>
public sealed record GetDomainRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }
}
