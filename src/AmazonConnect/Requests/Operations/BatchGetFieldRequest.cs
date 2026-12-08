using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetField operation.
/// </summary>
public sealed record BatchGetFieldRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsFieldsBatchRequest? Body { get; init; }
}
