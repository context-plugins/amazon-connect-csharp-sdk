using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of the profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProfileType>))]
public sealed class ProfileType : OpenStringEnum<ProfileType>
{
    private ProfileType(string value) : base(value)
    {
    }

    public static readonly ProfileType AccountProfile = new("ACCOUNT_PROFILE");

    public static readonly ProfileType Profile = new("PROFILE");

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
