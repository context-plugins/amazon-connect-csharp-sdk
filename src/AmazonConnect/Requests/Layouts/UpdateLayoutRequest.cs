using AmazonConnect.Models;

namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the UpdateLayout operation.
/// </summary>
public sealed record UpdateLayoutRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of the layout.
    /// </summary>
    public required string LayoutId { get; init; }

    public DomainsLayoutsRequestUpdateLayout? Body { get; init; }
}
