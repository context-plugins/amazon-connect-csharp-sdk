namespace AmazonConnect.Requests.Stop;

/// <summary>
/// The inputs of the StopUploadJob operation.
/// </summary>
public sealed record StopUploadJobRequest
{
    /// <summary>
    /// The unique name of the domain containing the upload job to stop.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the upload job to stop.
    /// </summary>
    public required string JobId { get; init; }
}
