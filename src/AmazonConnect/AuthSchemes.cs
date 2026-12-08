using AmazonConnect.Core;
using AmazonConnect.Core.Authentication;
using AmazonConnect.Core.Authentication.ApiKey;

namespace AmazonConnect;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonConnectClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CONNECT_SIGV4"));
    }
}
