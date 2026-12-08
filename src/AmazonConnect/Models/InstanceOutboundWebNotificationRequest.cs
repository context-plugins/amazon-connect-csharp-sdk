using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record InstanceOutboundWebNotificationRequest
{
    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    /// <summary>
    /// A unique identifier for the customer's web browser instance to which the notification is being sent.
    /// </summary>
    [JsonPropertyName("BrowserId")]
    public required string BrowserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique identifier for the customer's web session to which the notification is being sent.
    /// </summary>
    [JsonPropertyName("SessionId")]
    public required string SessionId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp, in Unix epoch time format, at which the web notification expires. After this time, the notification is no longer delivered to the customer's browser.
    /// </summary>
    [JsonPropertyName("ExpiresAt")]
    public required DateTimeOffset ExpiresAt { get; init; }

    [JsonPropertyName("Source")]
    public required WebNotificationSource Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Destination")]
    public required WidgetDestination Destination
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Content")]
    public required WebNotificationContent Content
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
