using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the DeleteProfileObject operation.
/// </summary>
public sealed record DeleteProfileObjectRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesObjectsDeleteRequest? Body { get; init; }
}
