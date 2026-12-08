using System;
using System.Text.Json.Serialization;
using AmazonConnect.Core.Enum;

namespace AmazonConnect.Models.Enums;

/// <summary>
/// The type of media. Valid values are: IMAGE_LOGO_FAVICON and IMAGE_LOGO_HORIZONTAL.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MediaTypeWorkspacesMediaRequest>))]
public sealed class MediaTypeWorkspacesMediaRequest : OpenStringEnum<MediaTypeWorkspacesMediaRequest>
{
    private MediaTypeWorkspacesMediaRequest(string value) : base(value)
    {
    }

    public static readonly MediaTypeWorkspacesMediaRequest ImageLogoLightFavicon = new("IMAGE_LOGO_LIGHT_FAVICON");

    public static readonly MediaTypeWorkspacesMediaRequest ImageLogoDarkFavicon = new("IMAGE_LOGO_DARK_FAVICON");

    public static readonly MediaTypeWorkspacesMediaRequest ImageLogoLightHorizontal = new(
        "IMAGE_LOGO_LIGHT_HORIZONTAL");

    public static readonly MediaTypeWorkspacesMediaRequest ImageLogoDarkHorizontal = new("IMAGE_LOGO_DARK_HORIZONTAL");

    public TResult Match<TResult>(Func<TResult> onImageLogoLightFavicon,
        Func<TResult> onImageLogoDarkFavicon,
        Func<TResult> onImageLogoLightHorizontal,
        Func<TResult> onImageLogoDarkHorizontal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ImageLogoLightFavicon => onImageLogoLightFavicon(),
            _ when this == ImageLogoDarkFavicon => onImageLogoDarkFavicon(),
            _ when this == ImageLogoLightHorizontal => onImageLogoLightHorizontal(),
            _ when this == ImageLogoDarkHorizontal => onImageLogoDarkHorizontal(),
            _ => otherwise(Value)
        };

    public void Match(Action onImageLogoLightFavicon,
        Action onImageLogoDarkFavicon,
        Action onImageLogoLightHorizontal,
        Action onImageLogoDarkHorizontal,
        Action<string> otherwise)
    {
        if (this == ImageLogoLightFavicon) onImageLogoLightFavicon();
        else if (this == ImageLogoDarkFavicon) onImageLogoDarkFavicon();
        else if (this == ImageLogoLightHorizontal) onImageLogoLightHorizontal();
        else if (this == ImageLogoDarkHorizontal) onImageLogoDarkHorizontal();
        else otherwise(Value);
    }
}
