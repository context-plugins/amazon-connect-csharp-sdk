using AmazonConnect.Models;

namespace AmazonConnect.Requests.PhoneNumber;

/// <summary>
/// The inputs of the ImportPhoneNumber operation.
/// </summary>
public sealed record ImportPhoneNumberRequest
{
    public PhoneNumberImportRequest? Body { get; init; }
}
