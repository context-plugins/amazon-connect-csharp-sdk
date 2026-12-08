namespace AmazonConnect.Requests.Users;

/// <summary>
/// The inputs of the GetFederationToken2 operation.
/// </summary>
public sealed record GetFederationToken2Request
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
