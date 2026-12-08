using AmazonConnect.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the UpdateInstanceAttribute operation.
/// </summary>
public sealed record UpdateInstanceAttributeRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The type of attribute. Only allowlisted customers can consume USE_CUSTOM_TTS_VOICES. To access this feature, contact Amazon Web Services Support for allowlisting. If you set the attribute type as MESSAGE_STREAMING, you need to update the Lex bot alias resource based policy to include the lex:RecognizeMessageAsync action for the connect instance ARN resource. If you set the attribute type AUTO_MUTE_AGENT_ON_HOLD to true, the system automatically mutes agents while they're on hold and unmutes them when they resume the contact. Agents can't change their mute state while on hold.
    /// </summary>
    public required AttributeTypeVariantVqqckn AttributeType { get; init; }

    public InstanceAttributeRequest? Body { get; init; }
}
