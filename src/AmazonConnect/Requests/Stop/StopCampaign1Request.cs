namespace AmazonConnect.Requests.Stop;

/// <summary>
/// The inputs of the StopCampaign1 operation.
/// </summary>
public sealed record StopCampaign1Request
{
    public required string Id { get; init; }
}
