using AmazonConnect.Models;

namespace AmazonConnect.Requests.Fields;

/// <summary>
/// The inputs of the UpdateField operation.
/// </summary>
public sealed record UpdateFieldRequest
{
    /// <summary>
    /// The unique identifier of the Cases domain.
    /// </summary>
    public required string DomainId { get; init; }

    /// <summary>
    /// The unique identifier of a field.
    /// </summary>
    public required string FieldId { get; init; }

    public DomainsFieldsRequestUpdateField? Body { get; init; }
}
