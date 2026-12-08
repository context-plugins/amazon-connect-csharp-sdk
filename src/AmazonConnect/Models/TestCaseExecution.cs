using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TestCaseExecution
{
    /// <summary>
    /// The timestamp when the test case execution started.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StartTime")]
    public DateTimeOffset? StartTime { get; init; }

    /// <summary>
    /// The timestamp when the test case execution ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndTime")]
    public DateTimeOffset? EndTime { get; init; }

    /// <summary>
    /// The identifier of the test case execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TestCaseExecutionId")]
    public string? TestCaseExecutionId { get; init; }

    /// <summary>
    /// The identifier of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TestCaseId")]
    public string? TestCaseId { get; init; }

    /// <summary>
    /// The status of the test case execution.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TestCaseExecutionStatus")]
    public TestCaseExecutionStatus? TestCaseExecutionStatus { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestCaseExecution? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return StartTime.ValueEquals(other.StartTime)
            && EndTime.ValueEquals(other.EndTime)
            && TestCaseExecutionId.ValueEquals(other.TestCaseExecutionId)
            && TestCaseId.ValueEquals(other.TestCaseId)
            && TestCaseExecutionStatus.ValueEquals(other.TestCaseExecutionStatus)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(StartTime);
        hash.AddValue(EndTime);
        hash.AddValue(TestCaseExecutionId);
        hash.AddValue(TestCaseId);
        hash.AddValue(TestCaseExecutionStatus);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
