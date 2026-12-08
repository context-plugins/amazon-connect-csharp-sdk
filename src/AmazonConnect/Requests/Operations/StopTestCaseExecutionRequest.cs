using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the StopTestCaseExecution operation.
/// </summary>
public sealed record StopTestCaseExecutionRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the test case execution to stop.
    /// </summary>
    public required string TestCaseExecutionId { get; init; }

    /// <summary>
    /// The identifier of the test case.
    /// </summary>
    public required string TestCaseId { get; init; }

    public TestCasesTestCaseExecutionIdStopExecutionRequest? Body { get; init; }
}
