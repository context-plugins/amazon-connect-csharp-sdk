using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainsMatchesRequest
{
    /// <summary>
    /// Specify the type of matching to get similar profiles for.
    /// </summary>
    [JsonPropertyName("MatchType")]
    public required MatchTypeAmazonConnectServiceOperationsApi MatchType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The string indicating the search key to be used.
    /// </summary>
    [JsonPropertyName("SearchKey")]
    public required string SearchKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The string based on SearchKey to be searched for similar profiles.
    /// </summary>
    [JsonPropertyName("SearchValue")]
    public required string SearchValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
