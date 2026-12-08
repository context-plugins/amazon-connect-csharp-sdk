using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UpdateProfileResponse
{
    /// <summary>
    /// The unique identifier of a customer profile.
    /// </summary>
    [JsonPropertyName("ProfileId")]
    public required string ProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
