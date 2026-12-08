using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record AliasConfiguration
{
    /// <summary>
    /// The email address ID.
    /// </summary>
    [JsonPropertyName("EmailAddressId")]
    public required string EmailAddressId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
