using System.Collections.Generic;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the ListContactReferences operation.
/// </summary>
public sealed record ListContactReferencesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the initial contact.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The type of reference.
    /// </summary>
    public required IReadOnlyList<ReferenceType> ReferenceTypes { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results. This is not expected to be set, because the value returned in the previous response is always null.
    /// </summary>
    public string? NextToken { get; init; }
}
