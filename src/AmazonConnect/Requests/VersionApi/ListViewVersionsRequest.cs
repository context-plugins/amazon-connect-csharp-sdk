namespace AmazonConnect.Requests.VersionApi;

/// <summary>
/// The inputs of the ListViewVersions operation.
/// </summary>
public sealed record ListViewVersionsRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the view. Both ViewArn and ViewId can be used.
    /// </summary>
    public required string ViewId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. The default MaxResult size is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
