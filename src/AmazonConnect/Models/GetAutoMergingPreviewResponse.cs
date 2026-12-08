using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record GetAutoMergingPreviewResponse
{
    /// <summary>
    /// The unique name of the domain.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of match groups in the domain that have been reviewed in this preview dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfMatchesInSample")]
    public int? NumberOfMatchesInSample { get; init; }

    /// <summary>
    /// The number of profiles found in this preview dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfProfilesInSample")]
    public int? NumberOfProfilesInSample { get; init; }

    /// <summary>
    /// The number of profiles that would be merged if this wasn't a preview dry run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumberOfProfilesWillBeMerged")]
    public int? NumberOfProfilesWillBeMerged { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
