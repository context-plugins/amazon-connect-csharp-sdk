using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignSchedule operation.
/// </summary>
public sealed record UpdateCampaignScheduleRequest
{
    public required string Id { get; init; }

    public V2CampaignsScheduleRequest? Body { get; init; }
}
