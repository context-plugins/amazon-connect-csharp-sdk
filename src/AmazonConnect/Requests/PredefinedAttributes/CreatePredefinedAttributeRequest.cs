using AmazonConnect.Models;

namespace AmazonConnect.Requests.PredefinedAttributes;

/// <summary>
/// The inputs of the CreatePredefinedAttribute operation.
/// </summary>
public sealed record CreatePredefinedAttributeRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    public PredefinedAttributesRequest? Body { get; init; }
}
