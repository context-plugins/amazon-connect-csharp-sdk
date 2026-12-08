using AmazonConnect.Models;

namespace AmazonConnect.Requests.TaskApi;

/// <summary>
/// The inputs of the UpdateTaskTemplate operation.
/// </summary>
public sealed record UpdateTaskTemplateRequest
{
    /// <summary>
    /// A unique identifier for the task template.
    /// </summary>
    public required string TaskTemplateId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public InstanceTaskTemplateRequestUpdateTaskTemplate? Body { get; init; }
}
