using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the DismissUserContact operation.
/// </summary>
public sealed record DismissUserContactRequest
{
    /// <summary>
    /// The identifier of the user account.
    /// </summary>
    public required string UserId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instanceId in the ARN of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public UsersContactRequest? Body { get; init; }
}
