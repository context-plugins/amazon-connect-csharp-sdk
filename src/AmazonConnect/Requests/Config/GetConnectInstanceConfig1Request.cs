namespace AmazonConnect.Requests.Config;

/// <summary>
/// The inputs of the GetConnectInstanceConfig1 operation.
/// </summary>
public sealed record GetConnectInstanceConfig1Request
{
    public required string ConnectInstanceId { get; init; }
}
