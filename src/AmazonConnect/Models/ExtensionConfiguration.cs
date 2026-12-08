using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record ExtensionConfiguration
{
    /// <summary>
    /// The list of allowed file extensions.
    /// </summary>
    [JsonPropertyName("AllowedExtensions")]
    public required IReadOnlyList<AllowedExtension> AllowedExtensions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExtensionConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AllowedExtensions.ValueEquals(other.AllowedExtensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AllowedExtensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
