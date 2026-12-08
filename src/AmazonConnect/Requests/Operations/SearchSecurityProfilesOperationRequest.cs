using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the SearchSecurityProfiles operation.
/// </summary>
public sealed record SearchSecurityProfilesOperationRequest
{
    public SearchSecurityProfilesRequest? Body { get; init; }
}
