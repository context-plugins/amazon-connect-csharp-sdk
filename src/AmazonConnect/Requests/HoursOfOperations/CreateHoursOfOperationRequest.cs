using AmazonConnect.Models;

namespace AmazonConnect.Requests.HoursOfOperations;

/// <summary>
/// The inputs of the CreateHoursOfOperation operation.
/// </summary>
public sealed record CreateHoursOfOperationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public HoursOfOperationsRequest? Body { get; init; }
}
