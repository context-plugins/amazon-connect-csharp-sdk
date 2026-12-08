namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the GetContactAttributes operation.
/// </summary>
public sealed record GetContactAttributesRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the initial contact.
    /// </summary>
    public required string InitialContactId { get; init; }
}
