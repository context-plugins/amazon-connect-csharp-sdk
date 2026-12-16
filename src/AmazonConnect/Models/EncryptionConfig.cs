using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Models;

namespace AmazonConnect.Models;

public record EncryptionConfig
{
    /// <summary>
    /// The type of encryption.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("EncryptionType")]
    public string EncryptionType { get; private init; } = "KMS";

    /// <summary>
    /// The full ARN of the encryption key. Be sure to provide the full ARN of the encryption key, not just the ID. Connect Customer supports only KMS keys with the default key spec of SYMMETRIC_DEFAULT .
    /// </summary>
    [JsonPropertyName("KeyId")]
    public required string KeyId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
