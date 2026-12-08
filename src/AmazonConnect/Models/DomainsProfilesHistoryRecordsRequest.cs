using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record DomainsProfilesHistoryRecordsRequest
{
    /// <summary>
    /// The identifier of the profile to be taken.
    /// </summary>
    [JsonPropertyName("ProfileId")]
    public required string ProfileId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Applies a filter to include profile history records only with the specified ObjectTypeName value in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ObjectTypeName")]
    public string? ObjectTypeName { get; init; }

    /// <summary>
    /// Applies a filter to include profile history records only with the specified ActionType value in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ActionType")]
    public ActionTypeDomainsProfilesHistoryRecordsRequest? ActionType { get; init; }

    /// <summary>
    /// Applies a filter to include profile history records only with the specified PerformedBy value in the response. The PerformedBy value can be the Amazon Resource Name (ARN) of the person or service principal who performed the action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PerformedBy")]
    public string? PerformedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
