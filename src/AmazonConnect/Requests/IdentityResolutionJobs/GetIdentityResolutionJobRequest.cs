namespace AmazonConnect.Requests.IdentityResolutionJobs;

/// <summary>
/// The inputs of the GetIdentityResolutionJob operation.
/// </summary>
public sealed record GetIdentityResolutionJobRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the Identity Resolution Job.
    /// </summary>
    public required string JobId { get; init; }
}
