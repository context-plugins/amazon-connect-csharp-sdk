using AmazonConnect.Models;

namespace AmazonConnect.Requests.TrafficDistributionGroupApi;

/// <summary>
/// The inputs of the CreateTrafficDistributionGroup operation.
/// </summary>
public sealed record CreateTrafficDistributionGroupRequest
{
    public TrafficDistributionGroupRequest? Body { get; init; }
}
