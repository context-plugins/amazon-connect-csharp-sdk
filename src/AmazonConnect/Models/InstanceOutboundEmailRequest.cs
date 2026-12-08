using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record InstanceOutboundEmailRequest
{
    [JsonPropertyName("FromEmailAddress")]
    public required EmailAddressInfo FromEmailAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("DestinationEmailAddress")]
    public required EmailAddressInfo DestinationEmailAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalRecipients")]
    public OutboundAdditionalRecipients? AdditionalRecipients { get; init; }

    [JsonPropertyName("EmailMessage")]
    public required OutboundEmailContent EmailMessage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Denotes the class of traffic. Only the CAMPAIGN traffic type is supported.
    /// </summary>
    [JsonPropertyName("TrafficType")]
    public required TrafficTypeAmazonConnectServiceOperationsApi TrafficType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCampaign")]
    public SourceCampaign? SourceCampaign { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. If not provided, the Amazon Web Services SDK populates this field. For more information about idempotency, see Making retries safe with idempotent APIs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
