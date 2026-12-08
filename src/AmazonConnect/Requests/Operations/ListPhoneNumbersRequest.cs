using System.Collections.Generic;
using AmazonConnect.Models.Enums;

namespace AmazonConnect.Requests.Operations;

/// <summary>
/// The inputs of the ListPhoneNumbers operation.
/// </summary>
public sealed record ListPhoneNumbersRequest
{
    /// <summary>
    /// The identifier of the Connect Customer instance. You can find the instance ID in the Amazon Resource Name (ARN) of the instance.
    /// </summary>
    public required string InstanceId { get; init; }

    /// <summary>
    /// The type of phone number. We recommend using ListPhoneNumbersV2 to return phone number types. While ListPhoneNumbers returns number types UIFN, SHARED, THIRD_PARTY_TF, and THIRD_PARTY_DID, it incorrectly lists them as TOLL_FREE or DID.
    /// </summary>
    public IReadOnlyList<PhoneNumberTypeListPhoneNumbers>? PhoneNumberTypes { get; init; }

    /// <summary>
    /// The ISO country code.
    /// </summary>
    public IReadOnlyList<PhoneNumberCountryCodeListPhoneNumbers>? PhoneNumberCountryCodes { get; init; }

    /// <summary>
    /// The token for the next set of results. Use the value returned in the previous response in the next request to retrieve the next set of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of results to return per page. The default MaxResult size is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
