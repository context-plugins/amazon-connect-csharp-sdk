using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchEmailAddresses operation.
/// </summary>
public sealed record SearchEmailAddressesOperationRequest
{
    public SearchEmailAddressesRequest? Body { get; init; }
}
