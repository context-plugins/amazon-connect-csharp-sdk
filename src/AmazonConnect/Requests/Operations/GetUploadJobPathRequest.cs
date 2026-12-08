namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetUploadJobPath operation.
/// </summary>
public sealed record GetUploadJobPathRequest
{
    /// <summary>
    /// The unique name of the domain containing the upload job.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique identifier of the upload job to retrieve the upload path for. This is generated from the CreateUploadJob API.
    /// </summary>
    public required string JobId { get; init; }
}
