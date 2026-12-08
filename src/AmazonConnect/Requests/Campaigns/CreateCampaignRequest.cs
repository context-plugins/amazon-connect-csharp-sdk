using AmazonConnect.Models;

namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the CreateCampaign operation.
/// </summary>
public sealed record CreateCampaignRequest
{
    public CampaignsRequest? Body { get; init; }
}
