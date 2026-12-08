using AmazonConnect.Models;

namespace AmazonConnect.Requests.Metadata;

/// <summary>
/// The inputs of the UpdatePhoneNumberMetadata operation.
/// </summary>
public sealed record UpdatePhoneNumberMetadataRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) or resource ID of the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }

    public PhoneNumberMetadataRequest? Body { get; init; }
}
