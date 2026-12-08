using AmazonConnect.Models;

namespace AmazonConnect.Requests.PredefinedAttributes;

/// <summary>
/// The inputs of the UpdatePredefinedAttribute operation.
/// </summary>
public sealed record UpdatePredefinedAttributeRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The name of the predefined attribute.
    /// </summary>
    public required string Name { get; init; }

    public PredefinedAttributesRequestUpdatePredefinedAttribute? Body { get; init; }
}
