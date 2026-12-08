using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateContactTaskTemplate operation.
/// </summary>
public sealed record UpdateContactTaskTemplateRequest
{
    public ContactTaskTemplateRequest? Body { get; init; }
}
