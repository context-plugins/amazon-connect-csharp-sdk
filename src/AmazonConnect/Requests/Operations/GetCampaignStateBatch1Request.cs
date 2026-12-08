using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCampaignStateBatch1 operation.
/// </summary>
public sealed record GetCampaignStateBatch1Request
{
    public V2CampaignsStateRequest? Body { get; init; }
}
