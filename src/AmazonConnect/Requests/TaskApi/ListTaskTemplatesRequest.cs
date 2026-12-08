using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.TaskApi;

/// <summary>
/// The inputs of the ListTaskTemplates operation.
/// </summary>
public sealed record ListTaskTemplatesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results. It is not expected that you set this because the value returned in the previous response is always null.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. It is not expected that you set this.
    /// </summary>
    public int? MaxResults { get; init; }

    /// <summary>
    /// Marks a template as ACTIVE or INACTIVE for a task to refer to it. Tasks can only be created from ACTIVE templates. If a template is marked as INACTIVE, then a task that refers to this template cannot be created.
    /// </summary>
    public StatusListTaskTemplates? Status { get; init; }

    /// <summary>
    /// The name of the task template.
    /// </summary>
    public string? Name { get; init; }
}
