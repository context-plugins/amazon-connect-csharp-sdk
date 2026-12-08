namespace AmazonConnect.Requests.ContactFlows;

/// <summary>
/// The inputs of the DisassociatePhoneNumberContactFlow operation.
/// </summary>
public sealed record DisassociatePhoneNumberContactFlowRequest
{
    /// <summary>
    /// A unique identifier for the phone number.
    /// </summary>
    public required string PhoneNumberId { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }
}
