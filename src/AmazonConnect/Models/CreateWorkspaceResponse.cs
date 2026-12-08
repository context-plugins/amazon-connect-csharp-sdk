using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateWorkspaceResponse
{
    /// <summary>
    /// The identifier of the workspace.
    /// </summary>
    [JsonPropertyName("WorkspaceId")]
    public required string WorkspaceId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the workspace.
    /// </summary>
    [JsonPropertyName("WorkspaceArn")]
    public required string WorkspaceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
