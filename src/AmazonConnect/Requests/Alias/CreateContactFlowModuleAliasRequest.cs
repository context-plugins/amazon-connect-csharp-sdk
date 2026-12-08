using AmazonConnect.Models;

namespace AmazonConnect.Requests.Alias;

/// <summary>
/// The inputs of the CreateContactFlowModuleAlias operation.
/// </summary>
public sealed record CreateContactFlowModuleAliasRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow module.
    /// </summary>
    public required string ContactFlowModuleId { get; init; }

    public ContactFlowModulesAliasRequest? Body { get; init; }
}
