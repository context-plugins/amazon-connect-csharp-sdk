using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the DeleteContactData operation.
/// </summary>
public sealed record DeleteContactDataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact. You can delete PII only from a contact that has been disconnected (is in a terminated state).
    /// </summary>
    public required string ContactId { get; init; }

    public ContactDeleteRequest? Body { get; init; }
}
