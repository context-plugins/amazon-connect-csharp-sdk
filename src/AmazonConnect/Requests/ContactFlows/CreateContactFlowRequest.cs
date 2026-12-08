using AmazonConnect.Models;

namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the CreateContactFlow operation.
/// </summary>
public sealed record CreateContactFlowRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ContactFlowsRequest? Body { get; init; }
}
