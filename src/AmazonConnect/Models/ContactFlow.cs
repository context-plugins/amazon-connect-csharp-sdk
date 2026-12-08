using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record ContactFlow
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Arn")]
    public string? Arn { get; init; }

    /// <summary>
    /// The identifier of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The name of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The type of the flow. For descriptions of the available types, see Choose a flow type in the Connect Customer Administrator Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public TypeAmazonConnectServiceContactFlowsApi? Type { get; init; }

    /// <summary>
    /// The type of flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public StateAmazonConnectServiceContactFlowsApi? State { get; init; }

    /// <summary>
    /// The status of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAmazonConnectServiceContactFlowsApi? Status { get; init; }

    /// <summary>
    /// The description of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The JSON string that represents the content of the flow. For an example, see Example flow in Connect Customer Flow language. Length Constraints: Minimum length of 1. Maximum length of 256000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Content")]
    public string? Content { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for this resource. For example, { "Tags": {"key1":"value1", "key2":"value2"} }.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Indicates the checksum value of the flow content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FlowContentSha256")]
    public string? FlowContentSha256 { get; init; }

    /// <summary>
    /// The identifier of the flow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Version")]
    public int? Version { get; init; }

    /// <summary>
    /// The description of the flow version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VersionDescription")]
    public string? VersionDescription { get; init; }

    /// <summary>
    /// The time at which the flow was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedTime")]
    public DateTimeOffset? LastModifiedTime { get; init; }

    /// <summary>
    /// The region in which the flow was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedRegion")]
    public string? LastModifiedRegion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ContactFlow? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Arn.ValueEquals(other.Arn)
            && Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Type.ValueEquals(other.Type)
            && State.ValueEquals(other.State)
            && Status.ValueEquals(other.Status)
            && Description.ValueEquals(other.Description)
            && Content.ValueEquals(other.Content)
            && Tags.ValueEquals(other.Tags)
            && FlowContentSha256.ValueEquals(other.FlowContentSha256)
            && Version.ValueEquals(other.Version)
            && VersionDescription.ValueEquals(other.VersionDescription)
            && LastModifiedTime.ValueEquals(other.LastModifiedTime)
            && LastModifiedRegion.ValueEquals(other.LastModifiedRegion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Arn);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Type);
        hash.AddValue(State);
        hash.AddValue(Status);
        hash.AddValue(Description);
        hash.AddValue(Content);
        hash.AddValue(Tags);
        hash.AddValue(FlowContentSha256);
        hash.AddValue(Version);
        hash.AddValue(VersionDescription);
        hash.AddValue(LastModifiedTime);
        hash.AddValue(LastModifiedRegion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
