using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record Preview
{
    [JsonPropertyName("PostAcceptTimeoutConfig")]
    public required PostAcceptTimeoutConfig PostAcceptTimeoutConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The actions the agent can perform after accepting the preview outbound contact.
    /// </summary>
    [JsonPropertyName("AllowedUserActions")]
    public required IReadOnlyList<AllowedUserAction> AllowedUserActions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Preview? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PostAcceptTimeoutConfig.ValueEquals(other.PostAcceptTimeoutConfig)
            && AllowedUserActions.ValueEquals(other.AllowedUserActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PostAcceptTimeoutConfig);
        hash.AddValue(AllowedUserActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
