using AmazonConnect.Models;

namespace AmazonConnect.Requests.Fields;

/// <summary>
/// The inputs of the CreateField operation.
/// </summary>
public sealed record CreateFieldRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsFieldsRequest? Body { get; init; }
}
