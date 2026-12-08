using AmazonConnect.Models;

namespace AmazonConnect.Requests.Overrides;

/// <summary>
/// The inputs of the UpdateHoursOfOperationOverride operation.
/// </summary>
public sealed record UpdateHoursOfOperationOverrideRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    public required string HoursOfOperationId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation override.
    /// </summary>
    public required string HoursOfOperationOverrideId { get; init; }

    public HoursOfOperationsOverridesHoursOfOperationOverrideIdRequest? Body { get; init; }
}
