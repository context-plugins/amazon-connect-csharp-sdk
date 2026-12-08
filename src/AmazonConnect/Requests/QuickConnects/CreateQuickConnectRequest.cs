using AmazonConnect.Models;

namespace AmazonConnect.Requests.QuickConnects;

/// <summary>
/// The inputs of the CreateQuickConnect operation.
/// </summary>
public sealed record CreateQuickConnectRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public QuickConnectsRequest? Body { get; init; }
}
