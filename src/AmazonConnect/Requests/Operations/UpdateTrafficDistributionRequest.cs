using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateTrafficDistribution operation.
/// </summary>
public sealed record UpdateTrafficDistributionRequest
{
    /// <summary>
    /// The identifier of the traffic distribution group. This can be the ID or the ARN if the API is being called in the Region where the traffic distribution group was created. The ARN must be provided if the call is from the replicated Region.
    /// </summary>
    public required string Id { get; init; }

    public TrafficDistributionRequest? Body { get; init; }
}
