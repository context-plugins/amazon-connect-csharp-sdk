using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the DeleteProfileKey operation.
/// </summary>
public sealed record DeleteProfileKeyRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesKeysDeleteRequest? Body { get; init; }
}
