using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record SalesforceSourceProperties
{
    /// <summary>
    /// The object specified in the Salesforce flow source.
    /// </summary>
    [JsonPropertyName("Object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The flag that enables dynamic fetching of new (recently added) fields in the Salesforce objects while running a flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableDynamicFieldUpdate")]
    public bool? EnableDynamicFieldUpdate { get; init; }

    /// <summary>
    /// Indicates whether Amazon AppFlow includes deleted files in the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IncludeDeletedRecords")]
    public bool? IncludeDeletedRecords { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
