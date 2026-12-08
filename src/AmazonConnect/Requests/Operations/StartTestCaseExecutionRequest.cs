using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the StartTestCaseExecution operation.
/// </summary>
public sealed record StartTestCaseExecutionRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the test case to execute.
    /// </summary>
    public required string TestCaseId { get; init; }

    public TestCasesStartExecutionRequest? Body { get; init; }
}
