using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchGetProfile operation.
/// </summary>
public sealed record BatchGetProfileRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsBatchGetProfilesRequest? Body { get; init; }
}
