using AmazonAppsync.Core;
using AmazonAppsync.Core.Authentication;
using AmazonAppsync.Core.Authentication.ApiKey;

namespace AmazonAppsync;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAppsyncClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_APPSYNC_SIGV4"));
    }
}
