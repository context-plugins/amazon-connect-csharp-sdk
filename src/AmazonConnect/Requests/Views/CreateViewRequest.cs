using AmazonConnect.Models;

namespace AmazonConnect.Requests.Views;

/// <summary>
/// The inputs of the CreateView operation.
/// </summary>
public sealed record CreateViewRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public ViewsRequest? Body { get; init; }
}
