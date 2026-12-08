using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExternalUrlConfig
{
    /// <summary>
    /// The URL to access the application.
    /// </summary>
    [JsonPropertyName("AccessUrl")]
    public required string AccessUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Additional URLs to allow list if different than the access URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ApprovedOrigins")]
    public IReadOnlyList<string>? ApprovedOrigins { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExternalUrlConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccessUrl.ValueEquals(other.AccessUrl)
            && ApprovedOrigins.ValueEquals(other.ApprovedOrigins)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccessUrl);
        hash.AddValue(ApprovedOrigins);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
