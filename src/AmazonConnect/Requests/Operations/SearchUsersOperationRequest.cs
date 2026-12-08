using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchUsers operation.
/// </summary>
public sealed record SearchUsersOperationRequest
{
    public SearchUsersRequest? Body { get; init; }
}
