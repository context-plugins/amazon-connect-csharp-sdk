using AmazonConnect.Models;

namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the SearchAvailablePhoneNumbers operation.
/// </summary>
public sealed record SearchAvailablePhoneNumbersRequest
{
    public PhoneNumberSearchAvailableRequest? Body { get; init; }
}
