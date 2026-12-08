using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ListTaskTemplatesResponse
{
    /// <summary>
    /// Provides details about a list of task templates belonging to an instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskTemplates")]
    public IReadOnlyList<TaskTemplateMetadata>? TaskTemplates { get; init; }

    /// <summary>
    /// If there are additional results, this is the token for the next set of results. This is always returned as a null in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListTaskTemplatesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TaskTemplates.ValueEquals(other.TaskTemplates)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TaskTemplates);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
