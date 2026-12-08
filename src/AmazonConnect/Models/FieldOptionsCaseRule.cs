using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record FieldOptionsCaseRule
{
    /// <summary>
    /// The identifier of the parent field that controls options.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentFieldId")]
    public string? ParentFieldId { get; init; }

    /// <summary>
    /// The identifier of the child field whose options are controlled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("childFieldId")]
    public string? ChildFieldId { get; init; }

    /// <summary>
    /// A mapping between a parent field option value and child field option values.
    /// </summary>
    [JsonPropertyName("parentChildFieldOptionsMappings")]
    public required IReadOnlyList<ParentChildFieldOptionsMapping> ParentChildFieldOptionsMappings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldOptionsCaseRule? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParentFieldId.ValueEquals(other.ParentFieldId)
            && ChildFieldId.ValueEquals(other.ChildFieldId)
            && ParentChildFieldOptionsMappings.ValueEquals(other.ParentChildFieldOptionsMappings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParentFieldId);
        hash.AddValue(ChildFieldId);
        hash.AddValue(ParentChildFieldOptionsMappings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
