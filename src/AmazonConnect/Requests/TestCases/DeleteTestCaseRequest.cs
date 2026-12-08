namespace AmazonConnect.Requests.TestCases;

/// <summary>
/// The inputs of the DeleteTestCase operation.
/// </summary>
public sealed record DeleteTestCaseRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the test case to delete.
    /// </summary>
    public required string TestCaseId { get; init; }
}
