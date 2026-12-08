using System;
using AmazonConnect.Models;

namespace AmazonConnect.Requests.TestCases;

/// <summary>
/// The inputs of the UpdateTestCase operation.
/// </summary>
public sealed record UpdateTestCaseRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the test case to update.
    /// </summary>
    public required string TestCaseId { get; init; }

    /// <summary>
    /// The time at which the resource was last modified.
    /// </summary>
    public DateTimeOffset? XAmzLastModifiedTime { get; init; }

    /// <summary>
    /// The region in which the resource was last modified
    /// </summary>
    public string? XAmzLastModifiedRegion { get; init; }

    public TestCasesRequestUpdateTestCase? Body { get; init; }
}
