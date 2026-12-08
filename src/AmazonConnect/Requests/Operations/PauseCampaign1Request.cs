namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the PauseCampaign1 operation.
/// </summary>
public sealed record PauseCampaign1Request
{
    public required string Id { get; init; }
}
