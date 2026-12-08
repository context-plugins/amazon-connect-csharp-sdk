using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the CreatePersistentContactAssociation operation.
/// </summary>
public sealed record CreatePersistentContactAssociationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// This is the contactId of the current contact that the CreatePersistentContactAssociation API is being called from.
    /// </summary>
    public required string InitialContactId { get; init; }

    public ContactPersistentContactAssociationRequest? Body { get; init; }
}
