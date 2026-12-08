namespace AmazonConnect.Requests.PredefinedAttributes;

/// <summary>
/// The inputs of the DescribePredefinedAttribute operation.
/// </summary>
public sealed record DescribePredefinedAttributeRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The name of the predefined attribute.
    /// </summary>
    public required string Name { get; init; }
}
