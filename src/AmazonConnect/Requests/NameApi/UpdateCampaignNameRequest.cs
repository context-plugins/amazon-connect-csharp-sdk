using AmazonConnect.Models;

namespace AmazonConnect.Requests.NameApi;

/// <summary>
/// The inputs of the UpdateCampaignName operation.
/// </summary>
public sealed record UpdateCampaignNameRequest
{
    public required string Id { get; init; }

    public CampaignsNameRequest? Body { get; init; }
}
