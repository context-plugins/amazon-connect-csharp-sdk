namespace AmazonConnect.Requests.Config;

/// <summary>
/// The inputs of the DeleteConnectInstanceConfig operation.
/// </summary>
public sealed record DeleteConnectInstanceConfigRequest
{
    public required string ConnectInstanceId { get; init; }
}
