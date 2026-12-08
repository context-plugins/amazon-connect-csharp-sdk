using AmazonConnect.Models;

namespace AmazonConnect.Requests.CommunicationLimitsApi;

/// <summary>
/// The inputs of the UpdateCampaignCommunicationLimits operation.
/// </summary>
public sealed record UpdateCampaignCommunicationLimitsRequest
{
    public required string Id { get; init; }

    public V2CampaignsCommunicationLimitsRequest? Body { get; init; }
}
