namespace AmazonConnect.Requests.UploadJobs;

/// <summary>
/// The inputs of the StartUploadJob operation.
/// </summary>
public sealed record StartUploadJobRequest
{
    /// <summary>
    /// The unique name of the domain containing the upload job to start.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the upload job to start.
    /// </summary>
    public required string JobId { get; init; }
}
