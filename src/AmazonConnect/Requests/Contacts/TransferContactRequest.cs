using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the TransferContact operation.
/// </summary>
public sealed record TransferContactRequest
{
    public ContactTransferRequest? Body { get; init; }
}
