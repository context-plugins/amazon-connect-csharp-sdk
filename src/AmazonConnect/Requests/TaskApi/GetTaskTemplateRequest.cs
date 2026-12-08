namespace AmazonConnect.Requests.TaskApi;

/// <summary>
/// The inputs of the GetTaskTemplate operation.
/// </summary>
public sealed record GetTaskTemplateRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A unique identifier for the task template.
    /// </summary>
    public required string TaskTemplateId { get; init; }

    /// <summary>
    /// The system generated version of a task template that is associated with a task, when the task is created.
    /// </summary>
    public string? SnapshotVersion { get; init; }
}
