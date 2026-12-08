namespace AmazonConnect.Requests.CommunicationLimitsApi;

/// <summary>
/// The inputs of the DeleteCampaignCommunicationLimits operation.
/// </summary>
public sealed record DeleteCampaignCommunicationLimitsRequest
{
    public required string Id { get; init; }

    public required string Config { get; init; }
}
