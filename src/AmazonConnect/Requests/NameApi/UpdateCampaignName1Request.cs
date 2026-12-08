using AmazonConnect.Models;

namespace AmazonConnect.Requests.NameApi;

/// <summary>
/// The inputs of the UpdateCampaignName1 operation.
/// </summary>
public sealed record UpdateCampaignName1Request
{
    public required string Id { get; init; }

    public V2CampaignsNameRequest? Body { get; init; }
}
