namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DeleteCampaignChannelSubtypeConfig operation.
/// </summary>
public sealed record DeleteCampaignChannelSubtypeConfigRequest
{
    public required string Id { get; init; }

    public required string ChannelSubtype { get; init; }
}
