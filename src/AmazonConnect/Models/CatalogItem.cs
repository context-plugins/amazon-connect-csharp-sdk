using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CatalogItem
{
    /// <summary>
    /// The unique identifier for the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Id")]
    public string? Id { get; init; }

    /// <summary>
    /// The display name of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    /// <summary>
    /// The product code or SKU of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Code")]
    public string? Code { get; init; }

    /// <summary>
    /// The type classification of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Type")]
    public string? Type { get; init; }

    /// <summary>
    /// The category to which the catalog item belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Category")]
    public string? Category { get; init; }

    /// <summary>
    /// A detailed description of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// Supplementary information about the catalog item beyond the basic description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AdditionalInformation")]
    public string? AdditionalInformation { get; init; }

    /// <summary>
    /// The URL link to the item's image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ImageLink")]
    public string? ImageLink { get; init; }

    /// <summary>
    /// The URL link to the item's detailed page or external resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Link")]
    public string? Link { get; init; }

    /// <summary>
    /// The timestamp when the catalog item was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// The timestamp when the catalog item was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    /// <summary>
    /// The price of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Price")]
    public string? Price { get; init; }

    /// <summary>
    /// Additional attributes or properties associated with the catalog item stored as key-value pairs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Attributes")]
    public IReadOnlyDictionary<string, string>? Attributes
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CatalogItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Name.ValueEquals(other.Name)
            && Code.ValueEquals(other.Code)
            && Type.ValueEquals(other.Type)
            && Category.ValueEquals(other.Category)
            && Description.ValueEquals(other.Description)
            && AdditionalInformation.ValueEquals(other.AdditionalInformation)
            && ImageLink.ValueEquals(other.ImageLink)
            && Link.ValueEquals(other.Link)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && UpdatedAt.ValueEquals(other.UpdatedAt)
            && Price.ValueEquals(other.Price)
            && Attributes.ValueEquals(other.Attributes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Name);
        hash.AddValue(Code);
        hash.AddValue(Type);
        hash.AddValue(Category);
        hash.AddValue(Description);
        hash.AddValue(AdditionalInformation);
        hash.AddValue(ImageLink);
        hash.AddValue(Link);
        hash.AddValue(CreatedAt);
        hash.AddValue(UpdatedAt);
        hash.AddValue(Price);
        hash.AddValue(Attributes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
