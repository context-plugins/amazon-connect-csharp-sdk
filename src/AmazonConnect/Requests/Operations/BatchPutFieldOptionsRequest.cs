using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the BatchPutFieldOptions operation.
/// </summary>
public sealed record BatchPutFieldOptionsRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of a field.
    /// </summary>
    public required string FieldId { get; init; }

    public DomainsFieldsOptionsRequest? Body { get; init; }
}
