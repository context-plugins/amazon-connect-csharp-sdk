namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the GetEffectiveHoursOfOperations operation.
/// </summary>
public sealed record GetEffectiveHoursOfOperationsRequest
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
    /// The date from when the hours of operation are listed.
    /// </summary>
    public required string FromDate { get; init; }

    /// <summary>
    /// The date until when the hours of operation are listed.
    /// </summary>
    public required string ToDate { get; init; }
}
