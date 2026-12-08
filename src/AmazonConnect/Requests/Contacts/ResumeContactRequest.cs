using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the ResumeContact operation.
/// </summary>
public sealed record ResumeContactRequest
{
    public ContactResumeRequest? Body { get; init; }
}
