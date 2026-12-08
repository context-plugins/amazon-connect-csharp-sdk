using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record UsersRoutingProfileRequest
{
    /// <summary>
    /// The identifier of the routing profile for the user.
    /// </summary>
    [JsonPropertyName("RoutingProfileId")]
    public required string RoutingProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
