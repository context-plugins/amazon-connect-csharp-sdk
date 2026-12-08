using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record EvaluationFormValidationFinding
{
    /// <summary>
    /// A code that identifies the type of validation issue found.
    /// </summary>
    [JsonPropertyName("IssueCode")]
    public required string IssueCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of evaluation form items affected by this finding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Items")]
    public IReadOnlyList<EvaluationFormValidationFindingItem>? Items { get; init; }

    /// <summary>
    /// A description of the validation issue.
    /// </summary>
    [JsonPropertyName("Description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A suggested fix for the validation issue.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Suggestion")]
    public string? Suggestion { get; init; }

    /// <summary>
    /// The severity of the finding. Valid values: WARNING, ERROR.
    /// </summary>
    [JsonPropertyName("Severity")]
    public required Severity Severity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EvaluationFormValidationFinding? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IssueCode.ValueEquals(other.IssueCode)
            && Items.ValueEquals(other.Items)
            && Description.ValueEquals(other.Description)
            && Suggestion.ValueEquals(other.Suggestion)
            && Severity.ValueEquals(other.Severity)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IssueCode);
        hash.AddValue(Items);
        hash.AddValue(Description);
        hash.AddValue(Suggestion);
        hash.AddValue(Severity);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
