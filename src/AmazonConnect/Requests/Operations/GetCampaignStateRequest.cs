namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCampaignState operation.
/// </summary>
public sealed record GetCampaignStateRequest
{
    public required string Id { get; init; }
}
