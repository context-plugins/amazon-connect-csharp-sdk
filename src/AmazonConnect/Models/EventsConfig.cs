using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EventsConfig
{
    /// <summary>
    /// A list of event parameters configurations that specify how different event types should be handled.
    /// </summary>
    [JsonPropertyName("EventParametersList")]
    public required IReadOnlyList<EventParameters> EventParametersList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EventsConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EventParametersList.ValueEquals(other.EventParametersList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EventParametersList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
