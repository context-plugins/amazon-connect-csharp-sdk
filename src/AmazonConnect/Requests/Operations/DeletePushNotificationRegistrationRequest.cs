namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the DeletePushNotificationRegistration operation.
/// </summary>
public sealed record DeletePushNotificationRegistrationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the registration.
    /// </summary>
    public required string RegistrationId { get; init; }

    /// <summary>
    /// The identifier of the contact within the Connect Customer instance.
    /// </summary>
    public required string ContactId { get; init; }
}
