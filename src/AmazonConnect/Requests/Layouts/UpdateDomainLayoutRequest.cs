using AmazonConnect.Models;

namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the UpdateDomainLayout operation.
/// </summary>
public sealed record UpdateDomainLayoutRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the layout.
    /// </summary>
    public required string LayoutDefinitionName { get; init; }

    public DomainsLayoutsRequestUpdateDomainLayout? Body { get; init; }
}
