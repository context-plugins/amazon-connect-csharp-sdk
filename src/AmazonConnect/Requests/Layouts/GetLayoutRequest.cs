namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the GetLayout operation.
/// </summary>
public sealed record GetLayoutRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of the layout.
    /// </summary>
    public required string LayoutId { get; init; }
}
