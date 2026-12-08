using AmazonConnect.Models;

namespace AmazonConnect.Requests.Content;

/// <summary>
/// The inputs of the UpdateContactFlowContent operation.
/// </summary>
public sealed record UpdateContactFlowContentRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }

    public ContactFlowsContentRequest? Body { get; init; }
}
