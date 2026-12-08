namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DeleteSession operation.
/// </summary>
public sealed record DeleteSessionRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the session to delete.
    /// </summary>
    public required string SessionId { get; init; }
}
