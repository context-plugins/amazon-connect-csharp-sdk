namespace AmazonConnect.Requests.Start;

/// <summary>
/// The inputs of the StartCampaign1 operation.
/// </summary>
public sealed record StartCampaign1Request
{
    public required string Id { get; init; }
}
