namespace AmazonConnect.Requests.Config;

/// <summary>
/// The inputs of the GetConnectInstanceConfig operation.
/// </summary>
public sealed record GetConnectInstanceConfigRequest
{
    public required string ConnectInstanceId { get; init; }
}
