using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the PutProfileObject operation.
/// </summary>
public sealed record PutProfileObjectRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesObjectsRequestPutProfileObject? Body { get; init; }
}
