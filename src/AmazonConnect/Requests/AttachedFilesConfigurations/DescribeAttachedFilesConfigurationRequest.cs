using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.AttachedFilesConfigurations;

/// <summary>
/// The inputs of the DescribeAttachedFilesConfiguration operation.
/// </summary>
public sealed record DescribeAttachedFilesConfigurationRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The scope of the attachment. Valid values are EMAIL, CHAT, CASE, and TASK.
    /// </summary>
    public required AttachmentScopeVariantRcslei AttachmentScope { get; init; }
}
