using System.Collections.Generic;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UntagContact operation.
/// </summary>
public sealed record UntagContactRequest
{
    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    public required string ContactId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// A list of tag keys. Existing tags on the contact whose keys are members of this list will be removed.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
