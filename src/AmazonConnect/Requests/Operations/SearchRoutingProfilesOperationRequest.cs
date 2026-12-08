using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchRoutingProfiles operation.
/// </summary>
public sealed record SearchRoutingProfilesOperationRequest
{
    public SearchRoutingProfilesRequest? Body { get; init; }
}
