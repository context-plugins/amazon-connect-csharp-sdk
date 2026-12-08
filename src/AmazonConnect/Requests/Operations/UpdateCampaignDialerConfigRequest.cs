using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the UpdateCampaignDialerConfig operation.
/// </summary>
public sealed record UpdateCampaignDialerConfigRequest
{
    public required string Id { get; init; }

    public CampaignsDialerConfigRequest? Body { get; init; }
}
