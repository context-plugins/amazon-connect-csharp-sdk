using AmazonConnect.Models;

namespace AmazonConnect.Requests.IdentityResolutionJobs;

/// <summary>
/// The inputs of the GetAutoMergingPreview operation.
/// </summary>
public sealed record GetAutoMergingPreviewRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsIdentityResolutionJobsAutoMergingPreviewRequest? Body { get; init; }
}
