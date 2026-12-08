using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the UpdateContactSchedule operation.
/// </summary>
public sealed record UpdateContactScheduleRequest
{
    public ContactScheduleRequest? Body { get; init; }
}
