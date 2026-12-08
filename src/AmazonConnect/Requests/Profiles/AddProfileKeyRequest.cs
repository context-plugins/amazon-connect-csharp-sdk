using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the AddProfileKey operation.
/// </summary>
public sealed record AddProfileKeyRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesKeysRequest? Body { get; init; }
}
