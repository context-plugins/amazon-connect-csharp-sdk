using AmazonConnect.Models;

namespace AmazonConnect.Requests.UploadJobs;

/// <summary>
/// The inputs of the CreateUploadJob operation.
/// </summary>
public sealed record CreateUploadJobRequest
{
    /// <summary>
    /// The unique name of the domain. Domain should be exists for the upload job to be created.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsUploadJobsRequest? Body { get; init; }
}
