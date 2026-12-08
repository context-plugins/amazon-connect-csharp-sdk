using AmazonConnect.Models;

namespace AmazonConnect.Requests.ContactFlowModules;

/// <summary>
/// The inputs of the CreateContactFlowModule operation.
/// </summary>
public sealed record CreateContactFlowModuleRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ContactFlowModulesRequest? Body { get; init; }
}
