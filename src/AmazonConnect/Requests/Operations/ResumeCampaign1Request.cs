namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ResumeCampaign1 operation.
/// </summary>
public sealed record ResumeCampaign1Request
{
    public required string Id { get; init; }
}
