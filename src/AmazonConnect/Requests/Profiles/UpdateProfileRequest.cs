using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the UpdateProfile operation.
/// </summary>
public sealed record UpdateProfileRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesRequestUpdateProfile? Body { get; init; }
}
