using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record DomainsCasesMergeRequest
{
    /// <summary>
    /// The unique identifier of the secondary case to merge into the primary case. The secondary case is closed when the merge finishes. Specify exactly one case ID.
    /// </summary>
    [JsonPropertyName("secondaryCaseIds")]
    public required IReadOnlyList<string> SecondaryCaseIds
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The fields whose values to take from the secondary case. You can only merge custom fields and the following system fields: assigned_queue, assigned_user, summary, and case_reason. If you select any other system field, the request fails with a ValidationException. For each field that can be merged, the merge works as follows: If you select the field, the primary case gets the secondary case's value. If the secondary case's value is empty, the primary case's value is cleared. If you don't select the field and the primary case has a value for it, the primary case keeps its value. If you don't sel
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldsConfiguration")]
    public IReadOnlyList<FieldsConfiguration>? FieldsConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("relatedItemsConfiguration")]
    public RelatedItemsConfiguration? RelatedItemsConfiguration { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performedBy")]
    public UserUnion? PerformedBy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DomainsCasesMergeRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecondaryCaseIds.ValueEquals(other.SecondaryCaseIds)
            && FieldsConfiguration.ValueEquals(other.FieldsConfiguration)
            && RelatedItemsConfiguration.ValueEquals(other.RelatedItemsConfiguration)
            && PerformedBy.ValueEquals(other.PerformedBy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecondaryCaseIds);
        hash.AddValue(FieldsConfiguration);
        hash.AddValue(RelatedItemsConfiguration);
        hash.AddValue(PerformedBy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
