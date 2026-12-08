using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListTestCaseExecutions operation.
/// </summary>
public sealed record ListTestCaseExecutionsRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// Filter executions by test case identifier.
    /// </summary>
    public string? TestCaseId { get; init; }

    /// <summary>
    /// Filter executions by test case name.
    /// </summary>
    public string? TestCaseName { get; init; }

    /// <summary>
    /// Filter executions that started after this time.
    /// </summary>
    public int? StartTime { get; init; }

    /// <summary>
    /// Filter executions that started before this time.
    /// </summary>
    public int? EndTime { get; init; }

    /// <summary>
    /// Filter executions by status.
    /// </summary>
    public StatusInitiated? Status { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    public int? MaxResults { get; init; }
}
