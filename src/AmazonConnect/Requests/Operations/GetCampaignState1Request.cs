namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCampaignState1 operation.
/// </summary>
public sealed record GetCampaignState1Request
{
    public required string Id { get; init; }
}
