using AmazonConnect.Models;

namespace AmazonConnect.Requests.Instances;

/// <summary>
/// The inputs of the CreateInstance operation.
/// </summary>
public sealed record CreateInstanceRequest
{
    public InstanceRequest? Body { get; init; }
}
