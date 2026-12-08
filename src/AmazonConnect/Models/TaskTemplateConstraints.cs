using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record TaskTemplateConstraints
{
    /// <summary>
    /// Lists the fields that are required to be filled by agents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequiredFields")]
    public IReadOnlyList<RequiredFieldInfo>? RequiredFields { get; init; }

    /// <summary>
    /// Lists the fields that are read-only to agents, and cannot be edited.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadOnlyFields")]
    public IReadOnlyList<ReadOnlyFieldInfo>? ReadOnlyFields { get; init; }

    /// <summary>
    /// Lists the fields that are invisible to agents.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InvisibleFields")]
    public IReadOnlyList<InvisibleFieldInfo>? InvisibleFields { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskTemplateConstraints? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RequiredFields.ValueEquals(other.RequiredFields)
            && ReadOnlyFields.ValueEquals(other.ReadOnlyFields)
            && InvisibleFields.ValueEquals(other.InvisibleFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RequiredFields);
        hash.AddValue(ReadOnlyFields);
        hash.AddValue(InvisibleFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
