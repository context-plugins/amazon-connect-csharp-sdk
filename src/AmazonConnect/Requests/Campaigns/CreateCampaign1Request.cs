using AmazonConnect.Models;

namespace AmazonConnect.Requests.Campaigns;

/// <summary>
/// The inputs of the CreateCampaign1 operation.
/// </summary>
public sealed record CreateCampaign1Request
{
    public V2CampaignsRequest? Body { get; init; }
}
