namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetTestCaseExecutionSummary operation.
/// </summary>
public sealed record GetTestCaseExecutionSummaryRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the test case.
    /// </summary>
    public required string TestCaseId { get; init; }

    /// <summary>
    /// The identifier of the test case execution.
    /// </summary>
    public required string TestCaseExecutionId { get; init; }
}
