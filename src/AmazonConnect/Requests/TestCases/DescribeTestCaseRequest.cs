using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.TestCases;

/// <summary>
/// The inputs of the DescribeTestCase operation.
/// </summary>
public sealed record DescribeTestCaseRequest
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
    /// The status of the test case version to retrieve. If not specified, returns the published version if available, otherwise returns the saved version.
    /// </summary>
    public StatusDescribeTestCase? Status { get; init; }
}
