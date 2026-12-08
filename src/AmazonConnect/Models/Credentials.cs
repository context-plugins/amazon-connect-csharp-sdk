using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record Credentials
{
    /// <summary>
    /// An access token generated for a federated user to access Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessToken")]
    public string? AccessToken { get; init; }

    /// <summary>
    /// A token generated with an expiration time for the session a user is logged in to Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessTokenExpiration")]
    public DateTimeOffset? AccessTokenExpiration { get; init; }

    /// <summary>
    /// Renews a token generated for a user to access the Connect Customer instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshToken")]
    public string? RefreshToken { get; init; }

    /// <summary>
    /// Renews the expiration timer for a generated token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshTokenExpiration")]
    public DateTimeOffset? RefreshTokenExpiration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
