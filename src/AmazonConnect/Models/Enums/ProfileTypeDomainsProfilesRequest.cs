using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// Determines the type of the profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileTypeDomainsProfilesRequest>))]
public sealed class ProfileTypeDomainsProfilesRequest : OpenStringEnum<ProfileTypeDomainsProfilesRequest>
{
    private ProfileTypeDomainsProfilesRequest(string value) : base(value)
    {
    }

    public static readonly ProfileTypeDomainsProfilesRequest AccountProfile = new("ACCOUNT_PROFILE");

    public static readonly ProfileTypeDomainsProfilesRequest Profile = new("PROFILE");

    public TResult Match<TResult>(Func<TResult> onAccountProfile,
        Func<TResult> onProfile,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccountProfile => onAccountProfile(),
            _ when this == Profile => onProfile(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccountProfile, Action onProfile, Action<string> otherwise)
    {
        if (this == AccountProfile) onAccountProfile();
        else if (this == Profile) onProfile();
        else otherwise(Value);
    }
}
