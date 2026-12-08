namespace AmazonConnect.Requests.ContactEvaluations;

/// <summary>
/// The inputs of the ListContactEvaluations operation.
/// </summary>
public sealed record ListContactEvaluationsRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results. This is not expected to be set because the value returned in the previous response is always null.
    /// </summary>
    public string? NextToken { get; init; }
}
