using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateUserHierarchyGroupResponse
{
    /// <summary>
    /// The identifier of the hierarchy group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupId")]
    public string? HierarchyGroupId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the hierarchy group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HierarchyGroupArn")]
    public string? HierarchyGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
