using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record TestCase
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The JSON string that represents the content of the test.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Content")]
    public string? Content { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EntryPoint")]
    public TestCaseEntryPoint? EntryPoint { get; init; }

    /// <summary>
    /// Defines the test attributes for precise data representation. The value must be a valid JSON string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InitializationData")]
    public string? InitializationData { get; init; }

    /// <summary>
    /// The description of the test case.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates the test status as either SAVED or PUBLISHED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusTestCase? Status { get; init; }

    /// <summary>
    /// The time at which the test case was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The region in which the test case was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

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

    /// <summary>
    /// The SHA256 hash of the test case content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TestCaseSha256")]
    public string? TestCaseSha256 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TestCase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Content.ValueEquals(other.Content)
            && EntryPoint.ValueEquals(other.EntryPoint)
            && InitializationData.ValueEquals(other.InitializationData)
            && Description.ValueEquals(other.Description)
            && Status.ValueEquals(other.Status)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && Tags.ValueEquals(other.Tags)
            && TestCaseSha256.ValueEquals(other.TestCaseSha256)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Content);
        hash.AddValue(EntryPoint);
        hash.AddValue(InitializationData);
        hash.AddValue(Description);
        hash.AddValue(Status);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(Tags);
        hash.AddValue(TestCaseSha256);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
