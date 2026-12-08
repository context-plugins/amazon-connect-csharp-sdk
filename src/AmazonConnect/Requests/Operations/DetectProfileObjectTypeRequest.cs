using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DetectProfileObjectType operation.
/// </summary>
public sealed record DetectProfileObjectTypeRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    public DomainsDetectObjectTypesRequest? Body { get; init; }
}
