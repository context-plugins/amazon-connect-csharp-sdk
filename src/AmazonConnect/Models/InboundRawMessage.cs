using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record InboundRawMessage
{
    /// <summary>
    /// The email subject.
    /// </summary>
    [JsonPropertyName("Subject")]
    public required string Subject
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The email message body.
    /// </summary>
    [JsonPropertyName("Body")]
    public required string Body
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Type of content, that is, text/plain or text/html.
    /// </summary>
    [JsonPropertyName("ContentType")]
    public required string ContentType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Headers present in inbound email.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Headers")]
    public IReadOnlyDictionary<string, string>? Headers
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InboundRawMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Subject.ValueEquals(other.Subject)
            && Body.ValueEquals(other.Body)
            && ContentType.ValueEquals(other.ContentType)
            && Headers.ValueEquals(other.Headers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Subject);
        hash.AddValue(Body);
        hash.AddValue(ContentType);
        hash.AddValue(Headers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
