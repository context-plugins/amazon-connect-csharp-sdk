using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.FlowAssociations;

/// <summary>
/// The inputs of the GetFlowAssociation operation.
/// </summary>
public sealed record GetFlowAssociationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The identifier of the resource. Amazon Web Services End User Messaging SMS phone number ARN when using SMS_PHONE_NUMBER Amazon Web Services End User Messaging Social phone number ARN when using WHATSAPP_MESSAGING_PHONE_NUMBER
    /// </summary>
    public required string ResourceId { get; init; }

    /// <summary>
    /// A valid resource type.
    /// </summary>
    public required ResourceTypeVariantJuscbe ResourceType { get; init; }
}
