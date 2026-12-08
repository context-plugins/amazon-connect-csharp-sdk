namespace AmazonConnect.Requests.Fields;

/// <summary>
/// The inputs of the DeleteField operation.
/// </summary>
public sealed record DeleteFieldRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// Unique identifier of the field.
    /// </summary>
    public required string FieldId { get; init; }
}
