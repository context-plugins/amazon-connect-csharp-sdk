using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetCampaignStateBatch operation.
/// </summary>
public sealed record GetCampaignStateBatchRequest
{
    public CampaignsStateRequest? Body { get; init; }
}
