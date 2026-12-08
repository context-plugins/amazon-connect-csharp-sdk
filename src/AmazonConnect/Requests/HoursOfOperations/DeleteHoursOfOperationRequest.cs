namespace AmazonConnect.Requests.HoursOfOperations;

/// <summary>
/// The inputs of the DeleteHoursOfOperation operation.
/// </summary>
public sealed record DeleteHoursOfOperationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier for the hours of operation.
    /// </summary>
    public required string HoursOfOperationId { get; init; }
}
