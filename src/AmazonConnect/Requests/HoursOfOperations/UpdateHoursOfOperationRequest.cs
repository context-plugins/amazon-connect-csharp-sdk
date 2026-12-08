using AmazonConnect.Models;

namespace AmazonConnect.Requests.HoursOfOperations;

/// <summary>
/// The inputs of the UpdateHoursOfOperation operation.
/// </summary>
public sealed record UpdateHoursOfOperationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the hours of operation.
    /// </summary>
    public required string HoursOfOperationId { get; init; }

    public HoursOfOperationsRequestUpdateHoursOfOperation? Body { get; init; }
}
