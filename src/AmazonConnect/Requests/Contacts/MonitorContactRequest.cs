using AmazonConnect.Models;

namespace AmazonConnect.Requests.Contacts;

/// <summary>
/// The inputs of the MonitorContact operation.
/// </summary>
public sealed record MonitorContactRequest
{
    public ContactMonitorRequest? Body { get; init; }
}
