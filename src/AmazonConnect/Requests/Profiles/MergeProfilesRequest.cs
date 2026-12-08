using AmazonConnect.Models;

namespace AmazonConnect.Requests.Profiles;

/// <summary>
/// The inputs of the MergeProfiles operation.
/// </summary>
public sealed record MergeProfilesRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsProfilesObjectsMergeRequest? Body { get; init; }
}
