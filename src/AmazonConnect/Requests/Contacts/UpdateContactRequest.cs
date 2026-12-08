using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateContact operation.
/// </summary>
public sealed record UpdateContactRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact. This is the identifier of the contact associated with the first interaction with your contact center.
    /// </summary>
    public required string ContactId { get; init; }

    public ContactsRequest? Body { get; init; }
}
