namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the DeleteDomainLayout operation.
/// </summary>
public sealed record DeleteDomainLayoutRequest
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    public required string DomainName { get; init; }

    /// <summary>
    /// The unique name of the layout.
    /// </summary>
    public required string LayoutDefinitionName { get; init; }
}
