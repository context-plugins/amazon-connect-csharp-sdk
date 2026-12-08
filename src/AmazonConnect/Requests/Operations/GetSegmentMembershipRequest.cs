using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetSegmentMembership operation.
/// </summary>
public sealed record GetSegmentMembershipRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The Id of the wanted segment. Needs to be a valid, and existing segment Id.
    /// </summary>
    public required string SegmentDefinitionName { get; init; }

    public DomainsSegmentsMembershipRequest? Body { get; init; }
}
