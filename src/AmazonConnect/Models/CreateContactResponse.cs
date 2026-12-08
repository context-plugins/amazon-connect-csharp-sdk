using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record CreateContactResponse
{
    /// <summary>
    /// The identifier of the contact in this instance of Connect Customer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactId")]
    public string? ContactId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the created contact.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ContactArn")]
    public string? ContactArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
