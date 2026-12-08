using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.AttributesApi;

/// <summary>
/// The inputs of the DescribeInstanceAttribute operation.
/// </summary>
public sealed record DescribeInstanceAttributeRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The type of attribute.
    /// </summary>
    public required AttributeTypeVariantVqqckn AttributeType { get; init; }
}
