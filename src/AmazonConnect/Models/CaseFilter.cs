using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

/// <summary>
/// Exactly one member is set.
/// </summary>
public record CaseFilter
{
    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("field")]
    public FieldFilter? Field { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("not")]
    public CaseFilter? Not { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tag")]
    public TagFilter? Tag { get; init; }

    /// <summary>
    /// Provides "and all" filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("andAll")]
    public IReadOnlyList<CaseFilter>? AndAll { get; init; }

    /// <summary>
    /// Provides "or all" filtering.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orAll")]
    public IReadOnlyList<CaseFilter>? OrAll { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CaseFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Field.ValueEquals(other.Field)
            && Not.ValueEquals(other.Not)
            && Tag.ValueEquals(other.Tag)
            && AndAll.ValueEquals(other.AndAll)
            && OrAll.ValueEquals(other.OrAll)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Field);
        hash.AddValue(Not);
        hash.AddValue(Tag);
        hash.AddValue(AndAll);
        hash.AddValue(OrAll);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
