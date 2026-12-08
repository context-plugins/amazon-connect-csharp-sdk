using AmazonConnect.Models;

namespace AmazonConnect.Requests.Overrides;

/// <summary>
/// The inputs of the CreateHoursOfOperationOverride operation.
/// </summary>
public sealed record CreateHoursOfOperationOverrideRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation
    /// </summary>
    public required string HoursOfOperationId { get; init; }

    public HoursOfOperationsOverridesRequest? Body { get; init; }
}
