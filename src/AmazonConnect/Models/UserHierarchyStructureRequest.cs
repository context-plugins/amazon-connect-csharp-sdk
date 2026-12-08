using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserHierarchyStructureRequest
{
    [JsonPropertyName("HierarchyStructure")]
    public required HierarchyStructureUpdate HierarchyStructure
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
