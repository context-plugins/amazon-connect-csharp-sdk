using AmazonConnect.Models;

namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the CreateContactFlowVersion operation.
/// </summary>
public sealed record CreateContactFlowVersionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }

    public ContactFlowsVersionRequest? Body { get; init; }
}
