using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EventStreamDestinationDetails
{
    /// <summary>
    /// The StreamARN of the destination to deliver profile events to. For example, arn:aws:kinesis:region:account-id:stream/stream-name.
    /// </summary>
    [JsonPropertyName("Uri")]
    public required string Uri
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The status of enabling the Kinesis stream as a destination for export.
    /// </summary>
    [JsonPropertyName("Status")]
    public required StatusAmazonConnectServiceEventStreamsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The timestamp when the status last changed to UNHEALHY.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnhealthySince")]
    public DateTimeOffset? UnhealthySince { get; init; }

    /// <summary>
    /// The human-readable string that corresponds to the error or success while enabling the streaming destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
