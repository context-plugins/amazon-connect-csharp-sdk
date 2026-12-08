using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Extensions;
using AmazonConnect.Core.Models;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Models;

public record PhoneNumberListRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) for Connect Customer instances or traffic distribution groups that phone number inbound traffic is routed through. If both TargetArn and InstanceId input are not provided, this API lists numbers claimed to all the Connect Customer instances belonging to your account in the same Amazon Web Services Region as the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TargetArn")]
    public string? TargetArn { get; init; }

    /// <summary>
    /// The identifier of the Connect Customer instance that phone numbers are claimed to. You can find the instance ID in the Amazon Resource Name (ARN) of the instance. If both TargetArn and InstanceId are not provided, this API lists numbers claimed to all the Connect Customer instances belonging to your account in the same Amazon Web Services Region as the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceId")]
    public string? InstanceId { get; init; }

    /// <summary>
    /// The maximum number of results to return per page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The ISO country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberCountryCodes")]
    public IReadOnlyList<PhoneNumberCountryCodePhoneNumberListRequest>? PhoneNumberCountryCodes { get; init; }

    /// <summary>
    /// The type of phone number.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberTypes")]
    public IReadOnlyList<PhoneNumberTypePhoneNumberListRequest>? PhoneNumberTypes { get; init; }

    /// <summary>
    /// The prefix of the phone number. If provided, it must contain + as part of the country code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PhoneNumberPrefix")]
    public string? PhoneNumberPrefix { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PhoneNumberListRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TargetArn.ValueEquals(other.TargetArn)
            && InstanceId.ValueEquals(other.InstanceId)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && PhoneNumberCountryCodes.ValueEquals(other.PhoneNumberCountryCodes)
            && PhoneNumberTypes.ValueEquals(other.PhoneNumberTypes)
            && PhoneNumberPrefix.ValueEquals(other.PhoneNumberPrefix)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TargetArn);
        hash.AddValue(InstanceId);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(PhoneNumberCountryCodes);
        hash.AddValue(PhoneNumberTypes);
        hash.AddValue(PhoneNumberPrefix);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
