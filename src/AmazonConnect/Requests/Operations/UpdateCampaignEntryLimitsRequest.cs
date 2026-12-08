using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignEntryLimits operation.
/// </summary>
public sealed record UpdateCampaignEntryLimitsRequest
{
    public required string Id { get; init; }

    public V2CampaignsEntryLimitsRequest? Body { get; init; }
}
