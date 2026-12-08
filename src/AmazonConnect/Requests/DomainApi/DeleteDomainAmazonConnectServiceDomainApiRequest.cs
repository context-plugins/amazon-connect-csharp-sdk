namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the DeleteDomainAmazonConnectServiceDomainApi operation.
/// </summary>
public sealed record DeleteDomainAmazonConnectServiceDomainApiRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
