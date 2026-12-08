namespace AmazonConnect.Requests.Notifications;

/// <summary>
/// The inputs of the ListUserNotifications operation.
/// </summary>
public sealed record ListUserNotificationsRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the user.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. Valid range is 1-1000.
    /// </summary>
    public int? MaxResults { get; init; }
}
