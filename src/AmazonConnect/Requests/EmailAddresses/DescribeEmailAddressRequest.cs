namespace AmazonConnect.Requests.EmailAddresses;

/// <summary>
/// The inputs of the DescribeEmailAddress operation.
/// </summary>
public sealed record DescribeEmailAddressRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the email address.
    /// </summary>
    public required string EmailAddressId { get; init; }
}
