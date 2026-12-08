namespace AmazonConnect.Requests.DomainApi;

/// <summary>
/// The inputs of the GetDomainAmazonConnectServiceDomainApi operation.
/// </summary>
public sealed record GetDomainAmazonConnectServiceDomainApiRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }
}
