using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ContactContent
{
    /// <summary>
    /// A unique identifier of a contact in Connect Customer.
    /// </summary>
    [JsonPropertyName("contactArn")]
    public required string ContactArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of channels to filter on for related items of type Contact.
    /// </summary>
    [JsonPropertyName("channel")]
    public required string Channel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The difference between the InitiationTimestamp and the DisconnectTimestamp of the contact.
    /// </summary>
    [JsonPropertyName("connectedToSystemTime")]
    public required DateTimeOffset ConnectedToSystemTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
