using AmazonConnect.Models;

namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the CreateLayout operation.
/// </summary>
public sealed record CreateLayoutRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    public DomainsLayoutsRequest? Body { get; init; }
}
