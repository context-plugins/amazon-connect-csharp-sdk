using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListEntitySecurityProfiles operation.
/// </summary>
public sealed record ListEntitySecurityProfilesRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public EntitySecurityProfilesSummaryRequest? Body { get; init; }
}
