namespace AmazonConnect.Requests.Layouts;

/// <summary>
/// The inputs of the DeleteLayout operation.
/// </summary>
public sealed record DeleteLayoutRequest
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
