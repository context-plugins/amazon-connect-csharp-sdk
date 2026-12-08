namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCampaignCommunicationTime operation.
/// </summary>
public sealed record DeleteCampaignCommunicationTimeRequest
{
    public required string Id { get; init; }

    public required string Config { get; init; }
}
