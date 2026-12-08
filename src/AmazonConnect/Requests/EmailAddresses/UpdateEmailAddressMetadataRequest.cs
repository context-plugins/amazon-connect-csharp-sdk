using AmazonConnect.Models;

namespace AmazonConnect.Requests.EmailAddresses;

/// <summary>
/// The inputs of the UpdateEmailAddressMetadata operation.
/// </summary>
public sealed record UpdateEmailAddressMetadataRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the email address.
    /// </summary>
    public required string EmailAddressId { get; init; }

    public EmailAddressesRequestUpdateEmailAddressMetadata? Body { get; init; }
}
