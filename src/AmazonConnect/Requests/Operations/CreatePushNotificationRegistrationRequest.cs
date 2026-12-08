using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the CreatePushNotificationRegistration operation.
/// </summary>
public sealed record CreatePushNotificationRegistrationRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public PushNotificationRegistrationsRequest? Body { get; init; }
}
