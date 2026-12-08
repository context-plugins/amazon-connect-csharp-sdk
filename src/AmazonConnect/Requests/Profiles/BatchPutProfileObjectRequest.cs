using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the BatchPutProfileObject operation.
/// </summary>
public sealed record BatchPutProfileObjectRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesObjectsBatchPutProfileObjectRequest? Body { get; init; }
}
