using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record WidgetDestination
{
    /// <summary>
    /// The identifier of the communication widget that delivers the notification to the customer's browser.
    /// </summary>
    [JsonPropertyName("WidgetId")]
    public required string WidgetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The identifier of the customer profile associated with the browser session that should receive the notification.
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
