using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EvaluationReviewNotificationRecipient
{
    /// <summary>
    /// The type of notification recipient.
    /// </summary>
    [JsonPropertyName("Type")]
    public string Type { get; } = "USER_ID";

    [JsonPropertyName("Value")]
    public required EvaluationReviewNotificationRecipientValue Value
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
