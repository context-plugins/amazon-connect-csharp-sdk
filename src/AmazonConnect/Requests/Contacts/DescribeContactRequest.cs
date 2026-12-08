namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the DescribeContact operation.
/// </summary>
public sealed record DescribeContactRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the contact.
    /// </summary>
    public required string ContactId { get; init; }
}
