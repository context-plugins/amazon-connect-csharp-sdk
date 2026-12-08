using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UserProficiency
{
    /// <summary>
    /// The name of user's proficiency. You must use name of predefined attribute present in the Connect Customer instance.
    /// </summary>
    [JsonPropertyName("AttributeName")]
    public required string AttributeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The value of user's proficiency. You must use value of predefined attribute present in the Connect Customer instance.
    /// </summary>
    [JsonPropertyName("AttributeValue")]
    public required string AttributeValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The level of the proficiency. The valid values are 1, 2, 3, 4 and 5.
    /// </summary>
    [JsonPropertyName("Level")]
    public required double Level { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
