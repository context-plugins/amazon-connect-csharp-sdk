using AmazonConnect.Models;

namespace AmazonConnect.Requests.Alias;

/// <summary>
/// The inputs of the UpdateContactFlowModuleAlias operation.
/// </summary>
public sealed record UpdateContactFlowModuleAliasRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the flow module.
    /// </summary>
    public required string ContactFlowModuleId { get; init; }

    /// <summary>
    /// The identifier of the alias.
    /// </summary>
    public required string AliasId { get; init; }

    public ContactFlowModulesAliasAliasIdRequest? Body { get; init; }
}
