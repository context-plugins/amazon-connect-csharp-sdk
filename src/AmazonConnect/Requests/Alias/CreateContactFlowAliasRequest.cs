using AmazonConnect.Models;

namespace AmazonConnect.Requests.Alias;

/// <summary>
/// The inputs of the CreateContactFlowAlias operation.
/// </summary>
public sealed record CreateContactFlowAliasRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    public required string ContactFlowId { get; init; }

    public ContactFlowsAliasRequest? Body { get; init; }
}
