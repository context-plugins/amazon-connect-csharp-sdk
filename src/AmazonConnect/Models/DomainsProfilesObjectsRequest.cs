using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsProfilesObjectsRequest
{
    /// <summary>
    /// The name of the profile object type.
    /// </summary>
    [JsonPropertyName("ObjectTypeName")]
    public required string ObjectTypeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    [JsonPropertyName("ProfileId")]
    public required string ProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectFilter")]
    public ObjectFilter? ObjectFilter { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
