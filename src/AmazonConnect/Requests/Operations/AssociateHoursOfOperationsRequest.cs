using AmazonConnect.Models;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the AssociateHoursOfOperations operation.
/// </summary>
public sealed record AssociateHoursOfOperationsRequest
{
    /// <summary>
    /// The identifier of the Amazon Connect instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the child hours of operation.
    /// </summary>
    public required string HoursOfOperationId { get; init; }

    public HoursOfOperationsAssociateHoursRequest? Body { get; init; }
}
