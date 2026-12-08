using AmazonConnect.Models;

namespace AmazonConnect.Requests.Applications;

/// <summary>
/// The inputs of the CreateApplication operation.
/// </summary>
public sealed record CreateApplicationRequest
{
    public ApplicationsRequest? Body { get; init; }
}
