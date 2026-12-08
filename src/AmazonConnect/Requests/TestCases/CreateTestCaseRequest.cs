using System;
using AmazonConnect.Models;

namespace AmazonConnect.Requests.TestCases;

/// <summary>
/// The inputs of the CreateTestCase operation.
/// </summary>
public sealed record CreateTestCaseRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// Id of the test case if you want to create it in a replica region using Amazon Connect Global Resiliency
    /// </summary>
    public string? XAmzResourceId { get; init; }

    /// <summary>
    /// The time at which the resource was last modified.
    /// </summary>
    public DateTimeOffset? XAmzLastModifiedTime { get; init; }

    /// <summary>
    /// The region in which the resource was last modified
    /// </summary>
    public string? XAmzLastModifiedRegion { get; init; }

    public TestCasesRequest? Body { get; init; }
}
