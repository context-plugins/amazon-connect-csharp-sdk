using AmazonConnect.Models;

namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the AssociatePhoneNumberContactFlow operation.
/// </summary>
public sealed record AssociatePhoneNumberContactFlowRequest
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }

    public PhoneNumberContactFlowRequest? Body { get; init; }
}
